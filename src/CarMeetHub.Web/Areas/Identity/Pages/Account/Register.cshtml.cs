using System.ComponentModel.DataAnnotations;
using CarMeetHub.Data.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

using static CarMeetHub.Common.ErrorMessages;
using static CarMeetHub.Common.GlobalConstants;
using static CarMeetHub.Common.ValidationConstants.User;

namespace CarMeetHub.Web.Areas.Identity.Pages.Account
{
    /// <summary>
    /// Overrides the default Identity UI registration page so that:
    ///  - the user enters a nickname;
    ///  - every new user is added to the "User" role.
    /// </summary>
    [AllowAnonymous]
    public class RegisterModel : PageModel
    {
        private readonly SignInManager<ApplicationUser> signInManager;
        private readonly UserManager<ApplicationUser> userManager;
        private readonly ILogger<RegisterModel> logger;

        public RegisterModel(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            ILogger<RegisterModel> logger)
        {
            this.userManager = userManager;
            this.signInManager = signInManager;
            this.logger = logger;
        }

        [BindProperty]
        public InputModel Input { get; set; } = new();

        public string? ReturnUrl { get; set; }

        public void OnGet(string? returnUrl = null)
        {
            this.ReturnUrl = returnUrl;
        }

        public async Task<IActionResult> OnPostAsync(string? returnUrl = null)
        {
            returnUrl ??= this.Url.Content("~/");

            if (!this.ModelState.IsValid)
            {
                return this.Page();
            }

            var user = new ApplicationUser
            {
                UserName = this.Input.Email,
                Email = this.Input.Email,
                Nickname = this.Input.Nickname.Trim(),
            };

            var result = await this.userManager.CreateAsync(user, this.Input.Password);

            if (result.Succeeded)
            {
                await this.userManager.AddToRoleAsync(user, UserRoleName);
                this.logger.LogInformation("User {Email} created a new account.", this.Input.Email);

                await this.signInManager.SignInAsync(user, isPersistent: false);

                // LocalRedirect prevents open-redirect attacks through returnUrl
                return this.LocalRedirect(returnUrl);
            }

            foreach (var error in result.Errors)
            {
                this.ModelState.AddModelError(string.Empty, error.Description);
            }

            return this.Page();
        }

        public class InputModel
        {
            [Required(ErrorMessage = RequiredField)]
            [EmailAddress(ErrorMessage = "Невалиден имейл адрес.")]
            [Display(Name = "Имейл")]
            public string Email { get; set; } = null!;

            [Required(ErrorMessage = RequiredField)]
            [StringLength(NicknameMaxLength, MinimumLength = NicknameMinLength, ErrorMessage = StringLengthMessage)]
            [Display(Name = "Псевдоним")]
            public string Nickname { get; set; } = null!;

            [Required(ErrorMessage = RequiredField)]
            [StringLength(100, MinimumLength = 6, ErrorMessage = StringLengthMessage)]
            [DataType(DataType.Password)]
            [Display(Name = "Парола")]
            public string Password { get; set; } = null!;

            [DataType(DataType.Password)]
            [Display(Name = "Потвърди паролата")]
            [Compare(nameof(Password), ErrorMessage = "Паролите не съвпадат.")]
            public string ConfirmPassword { get; set; } = null!;
        }
    }
}
