using CarMeetHub.Data;
using CarMeetHub.Data.Models;
using CarMeetHub.Web.Infrastructure.Extensions;
using CarMeetHub.Web.Infrastructure.Filters;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ---------- Database ----------
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");

builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlServer(connectionString));

// ---------- Identity (Users + Roles) ----------
builder.Services
    .AddDefaultIdentity<ApplicationUser>(options =>
    {
        options.SignIn.RequireConfirmedAccount = false;
        options.User.RequireUniqueEmail = true;
        options.Password.RequiredLength = 6;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = true;
        options.Password.RequireNonAlphanumeric = false;
        options.Lockout.MaxFailedAccessAttempts = 5;
    })
    .AddRoles<IdentityRole>()
    .AddEntityFrameworkStores<ApplicationDbContext>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
    options.Cookie.HttpOnly = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
});

// ---------- MVC ----------
builder.Services.AddControllersWithViews(options =>
{
    // CSRF protection for every unsafe HTTP method (POST/PUT/DELETE), including the AJAX API
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());

    // Translates service-layer exceptions to proper HTTP results
    options.Filters.Add<ServiceExceptionFilter>();
});

builder.Services.AddRazorPages();

builder.Services.AddAntiforgery(options =>
{
    // The AJAX calls send the token in this header
    options.HeaderName = "X-CSRF-TOKEN";
});

// ---------- Application services (DI) ----------
builder.Services.AddApplicationServices();

var app = builder.Build();

// ---------- HTTP pipeline ----------
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/Error/500");
    app.UseHsts();
}

// Custom pages for 404, 403, 400 and others
app.UseStatusCodePagesWithReExecute("/Error/{0}");

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

// Applies migrations and seeds the initial data
await app.PrepareDatabaseAsync();

await app.RunAsync();
