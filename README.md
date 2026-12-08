# 🏁 CarMeetHub

**CarMeetHub** е уеб платформа за автомобилната общност в България. Потребителите организират и посещават автомобилни срещи (Cars & Coffee, круизи, пистови дни, изложения, дрифт), показват автомобилите си в личен „гараж“ и обсъждат събитията чрез коментари в реално време.

Проектът е разработен с **ASP.NET Core 8 MVC** като индивидуален проект за курса *ASP.NET Advanced* в SoftUni.

---

## 📑 Съдържание

1. [Концепция](#-концепция)
2. [Функционалности](#-функционалности)
3. [Технологии](#-технологии)
4. [Архитектура](#-архитектура)
5. [Модел на данните](#-модел-на-данните)
6. [Услуги (Services)](#-услуги-services)
7. [Валидация](#-валидация)
8. [Сигурност](#-сигурност)
9. [Обработка на грешки](#-обработка-на-грешки)
10. [Начални данни (Seeding)](#-начални-данни-seeding)
11. [Инсталация и стартиране](#-инсталация-и-стартиране)
12. [Тестове и покритие](#-тестове-и-покритие)
13. [Дизайн решения](#-дизайн-решения)
14. [Екранни снимки](#-екранни-снимки)

---

## 💡 Концепция

Автомобилните срещи в България обикновено се организират в разпокъсани групи в социалните мрежи. CarMeetHub събира всичко на едно място:

- **Организаторът** публикува среща с дата, град, адрес, тип и ограничен брой места.
- **Участниците** разглеждат, филтрират и се записват за срещи с един клик, като виждат колко места остават.
- **Всеки** може да покаже колите си в личния си гараж – марка, модел, година, мощност, цвят, снимка и описание.
- **Администраторите** управляват номенклатурите (марки и градове), модерират срещите и управляват ролите на потребителите.

---

## ✨ Функционалности

### Гост (нерегистриран потребител)
- Начална страница с предстоящи срещи.
- Списък със срещи с **търсене**, **филтри** (град, тип, минали/предстоящи), **сортиране** (най-скоро, най-нови, най-популярни) и **странициране**.
- Детайли за среща и **зареждане на коментарите чрез AJAX**.
- Галерия с автомобилите на общността с търсене, филтър по марка и странициране.
- Регистрация и вход.

### Потребител (роля `User`)
- Създаване, редакция и изтриване на **собствени** срещи.
- **Записване / отписване** за среща (с проверки за свободни места, минала дата, двойно записване и организатор).
- Страница „Моите срещи“ – организирани и такива, в които участва.
- „Моят гараж“ – добавяне, редакция и изтриване на собствени автомобили.
- Добавяне и изтриване на **собствени коментари чрез AJAX** (без презареждане на страницата).

### Администратор (роля `Administrator`)
- **Админ табло** със статистика (потребители, автомобили, срещи, коментари, най-активни градове).
- CRUD за **марки** и **градове** (с проверки за уникалност и свързани данни).
- **Модерация на срещи** – преглед на всички срещи (включително изтритите), изтриване и възстановяване.
- **Управление на потребители** – търсене, даване и отнемане на администраторски права.
- Може да редактира/изтрива всяка среща, автомобил или коментар.

---

## 🛠 Технологии

| Категория | Технология |
|---|---|
| Framework | ASP.NET Core 8.0 MVC, Razor Views, Razor Pages (Identity) |
| База данни | Microsoft SQL Server (LocalDB по подразбиране) |
| ORM | Entity Framework Core 8 (Code First, миграции, Fluent API) |
| Автентикация | ASP.NET Core Identity – роли `User` и `Administrator` |
| Front-end | Bootstrap 5.3 (тъмна тема), Bootstrap Icons, собствен CSS |
| JavaScript | jQuery Validation + Unobtrusive, Fetch API (AJAX) |
| Тестове | xUnit, EF Core InMemory провайдър, coverlet |
| IDE | Visual Studio 2022 / JetBrains Rider |

---

## 🏗 Архитектура

Решението е разделено на **слоеве** с ясно разделени отговорности (strong cohesion, loose coupling). Зависимостите вървят само „надолу“, а контролерите работят единствено с интерфейси на услугите.

```
┌──────────────────────────────────────────────────────────┐
│  CarMeetHub.Web            (Presentation)                 │
│  Controllers, Areas (Admin, Identity), Views, wwwroot,     │
│  филтри, DI регистрация, error handling                    │
└──────────────┬───────────────────────────────────────────┘
               │ IMeetService, ICarService, ...
┌──────────────▼───────────────────────────────────────────┐
│  CarMeetHub.Services        (Business logic)               │
│  Contracts (интерфейси), Implementations, Exceptions       │
└──────────────┬───────────────────────────┬───────────────┘
               │                           │
┌──────────────▼──────────────┐ ┌──────────▼──────────────┐
│ CarMeetHub.Data             │ │ CarMeetHub.Web.ViewModels│
│ DbContext, Configurations,  │ │ View/Input модели,       │
│ Seeding                     │ │ PagedResult, валидации   │
└──────────────┬──────────────┘ └──────────┬──────────────┘
               │                           │
┌──────────────▼───────────────────────────▼──────────────┐
│ CarMeetHub.Data.Models   (Entities)                       │
└──────────────┬───────────────────────────────────────────┘
┌──────────────▼───────────────────────────────────────────┐
│ CarMeetHub.Common        (константи, съобщения за грешки) │
└──────────────────────────────────────────────────────────┘
```

### Проекти

| Проект | Отговорност |
|---|---|
| `CarMeetHub.Common` | Глобални константи (роли, размер на страница), валидационни константи, текстове на грешки. |
| `CarMeetHub.Data.Models` | Entity класовете, базови абстрактни класове `BaseEntity<TKey>` и `BaseDeletableEntity<TKey>`, интерфейси `IAuditInfo` и `IDeletableEntity`, enum `MeetType`. |
| `CarMeetHub.Data` | `ApplicationDbContext`, Fluent API конфигурации (`IEntityTypeConfiguration<T>`), глобален soft-delete филтър, автоматично попълване на `CreatedOn`/`ModifiedOn`, seed-ъри. |
| `CarMeetHub.Web.ViewModels` | Модели за изгледите и формите, `PagedResult<T>`, собствени валидационни атрибути `[FutureDate]` и `[NotInFutureYear]`. |
| `CarMeetHub.Services` | Цялата бизнес логика. Всяка услуга има интерфейс (`Contracts`) и реализация (`Implementations`). Собствена йерархия от изключения. |
| `CarMeetHub.Web` | MVC приложението – контролери, Areas, изгледи, статични файлове, конфигурация на pipeline-a. |
| `CarMeetHub.Services.Tests` | Unit тестове на услугите. |

### Areas

- **`Admin`** – административен панел. Всички контролери наследяват `AdminBaseController`, маркиран с `[Area("Admin")]` и `[Authorize(Roles = "Administrator")]`. Има собствен вложен layout (`_AdminLayout`) със странично меню.
- **`Identity`** – стандартният ASP.NET Identity UI. Страницата **Register** е презаписана, за да изисква псевдоним и да добавя новия потребител в роля `User`.

### Контролери

| Контролер | Описание |
|---|---|
| `HomeController` | Начална страница, „За проекта“. |
| `MeetsController` | Списък/търсене/филтри/странициране, детайли, създаване, редакция, изтриване, записване/отписване, „Моите срещи“. |
| `CarsController` | Галерия, детайли, гараж, CRUD на автомобили. |
| `CommentsController` | **RESTful API** (`api/comments`) – GET/POST/DELETE, използвано чрез AJAX. |
| `ErrorController` | Собствени страници за 404, 500 и други кодове. |
| `Admin/DashboardController` | Статистика. |
| `Admin/BrandsController` | CRUD на марки. |
| `Admin/CitiesController` | CRUD на градове. |
| `Admin/UsersController` | Списък на потребители, даване/отнемане на роля Administrator. |
| `Admin/MeetsController` | Модерация – изтриване и възстановяване на срещи. |

### Изгледи (Views) – общо 25+ страници

`Home/Index`, `Home/About`, `Meets/Index`, `Meets/Details`, `Meets/Create`, `Meets/Edit`, `Meets/Delete`, `Meets/Mine`, `Cars/Index`, `Cars/Details`, `Cars/Create`, `Cars/Edit`, `Cars/Delete`, `Cars/Mine`, `Error/NotFound`, `Error/ServerError`, `Error/General`, `Admin/Dashboard/Index`, `Admin/Brands/Index|Create|Edit`, `Admin/Cities/Index|Create|Edit`, `Admin/Users/Index`, `Admin/Meets/Index`, `Identity/Account/Register` (+ стандартните Identity страници).

**Partial views:** `_MeetCard`, `_CarCard`, `_Pagination`, `_StatusMessages`, `_LoginPartial`, `_ValidationScriptsPartial`, `_MeetForm`, `_CarForm`, `_CommentsSection`, `_BrandForm`, `_CityForm`.

**Sections:** `Scripts`, `Styles`, `Hero` (използвана на началната страница). Вложеният `_AdminLayout` предава секцията `Scripts` към основния layout.

### ООП принципи

- **Капсулация** – услугите скриват `DbContext`; контролерите не знаят нищо за EF Core. `PagedResult<T>` изчислява сам `TotalPages`, `HasNextPage` и т.н.
- **Наследяване** – `BaseEntity<TKey>` → `BaseDeletableEntity<TKey>` → `CarMeet`, `Comment`; `BaseController` и `AdminBaseController`; `MeetListItemViewModel` → `MeetDetailsViewModel` / `AdminMeetViewModel`.
- **Абстракция** – интерфейси за всички услуги (`IMeetService` и др.), `ISeeder`, `IAuditInfo`, `IDeletableEntity`, абстрактният `ServiceException`.
- **Полиморфизъм** – `ServiceException.StatusCode` е абстрактно свойство, презаписано във всяко конкретно изключение; `ServiceExceptionFilter` обработва всички изключения еднообразно. Seed-ърите се изпълняват през общия интерфейс `ISeeder`.

### Dependency Injection

Използва се вграденият DI контейнер на ASP.NET Core. Всички услуги се регистрират със **Scoped** живот в `ServiceCollectionExtensions.AddApplicationServices()`:

```csharp
services.AddScoped<IMeetService, MeetService>();
services.AddScoped<ICarService, CarService>();
// ...
```

---

## 🗃 Модел на данните

| Entity | Описание | Ключови полета |
|---|---|---|
| `ApplicationUser` | Потребител (наследява `IdentityUser`) | `Nickname`, `CreatedOn` |
| `Brand` | Марка автомобил | `Name` (уникално), `Country` |
| `City` | Град | `Name` (уникално) |
| `Car` | Автомобил в гаража на потребител | `Model`, `Year`, `Horsepower`, `Color`, `ImageUrl`, `BrandId`, `OwnerId` |
| `CarMeet` | Автомобилна среща (soft delete) | `Title`, `Description`, `StartsOn`, `Address`, `Type`, `MaxAttendees`, `CityId`, `OrganizerId` |
| `MeetAttendance` | Връзка много-към-много потребител ↔ среща | композитен ключ (`UserId`, `MeetId`), `JoinedOn` |
| `Comment` | Коментар към среща (soft delete) | `Content`, `AuthorId`, `MeetId` |

**Връзки:**

- `Brand 1 ─ * Car`, `ApplicationUser 1 ─ * Car`
- `City 1 ─ * CarMeet`, `ApplicationUser (организатор) 1 ─ * CarMeet`
- `CarMeet * ─ * ApplicationUser` чрез `MeetAttendance`
- `CarMeet 1 ─ * Comment`, `ApplicationUser 1 ─ * Comment`

Каскадното изтриване е изключено (`Restrict`) за всички връзки към потребители, марки и градове, за да се избегнат множествени каскадни пътища в SQL Server и случайна загуба на данни. Срещите и коментарите се изтриват „меко“ (`IsDeleted`) и се скриват от **глобален query filter**, приложен автоматично в `OnModelCreating` за всеки тип, който имплементира `IDeletableEntity`.

---

## ⚙ Услуги (Services)

| Услуга | Отговорности |
|---|---|
| `IMeetService` | Търсене, филтриране, сортиране и странициране; детайли; „Моите срещи“; създаване/редакция/изтриване с проверка на права; записване/отписване с бизнес правила; админ списък и възстановяване. |
| `ICarService` | Галерия с търсене и странициране, гараж, детайли, CRUD с проверка за собственост. |
| `ICommentService` | Коментари към среща, добавяне, меко изтриване (автор или администратор). |
| `IBrandService` | CRUD на марки, уникално име (без значение от главни/малки букви), забрана за изтриване на марка с автомобили. |
| `ICityService` | CRUD на градове, уникално име, забрана за изтриване на град със срещи. |
| `IUserService` | Списък с потребители и роли, даване/отнемане на роля Administrator (не може да премахнете собствените си права). |
| `IStatisticsService` | Данни за админ таблото. |

Услугите хвърлят изключения от собствената йерархия:

```
ServiceException (abstract, StatusCode)
├── EntityNotFoundException      → 404
├── UnauthorizedActionException  → 403
└── BusinessRuleException        → 400 / съобщение към потребителя
```

---

## ✅ Валидация

Валидацията е на **три нива**:

1. **Клиентска** – jQuery Validation + Unobtrusive (атрибутите `data-val-*` се генерират от DataAnnotations). Собственият атрибут `[FutureDate]` имплементира `IClientModelValidator` и има JavaScript адаптер (`wwwroot/js/validation.js`), т.е. работи и в браузъра.
2. **Сървърна** – DataAnnotations във View/Input моделите (`[Required]`, `[StringLength]`, `[Range]`, `[Url]`, `[EnumDataType]`, `[Compare]`, `[FutureDate]`, `[NotInFutureYear]`) + проверка на `ModelState` във всеки POST; услугите допълнително проверяват бизнес правилата (съществуваща марка/град, дата в бъдещето, свободни места, права и др.).
3. **В базата данни** – `MaxLength`, `Required`, уникални индекси (`Brand.Name`, `City.Name`), композитен ключ на `MeetAttendance` и **check constraints**:
   - `CK_Cars_Year` – година между 1886 и 2100
   - `CK_Cars_Horsepower` – мощност между 1 и 2000
   - `CK_CarMeets_MaxAttendees` – между 2 и 1000
   - `CK_CarMeets_Type` – валидна стойност на enum-a
   - `CK_Brands_Name_NotEmpty`, `CK_Cities_Name_NotEmpty`

Всички съобщения за грешки са на български и са изнесени в `CarMeetHub.Common/ErrorMessages.cs`.

---

## 🔒 Сигурност

| Заплаха | Защита |
|---|---|
| **SQL Injection** | Всички заявки минават през EF Core LINQ → параметризирани SQL заявки. Няма raw SQL. |
| **XSS** | Razor енкодира целия изход; `Html.Raw` не се използва за потребителско съдържание. Многоредовият текст се показва с CSS `white-space: pre-line`. AJAX коментарите се вмъкват с `textContent` (никога `innerHTML`). `[Url]` позволява само `http/https/ftp` адреси за снимки (без `javascript:`). |
| **CSRF** | Глобален `AutoValidateAntiforgeryTokenAttribute` за всички POST/PUT/DELETE заявки – включително API-то; AJAX заявките изпращат токена в хедър `X-CSRF-TOKEN`. |
| **Parameter tampering / overposting** | Формите се bind-ват към отделни Input модели (не към entity-та). Правата (собственик / организатор / администратор) се проверяват **на сървъра** в услугите при всяка операция, не само в UI-а. Номерът на страница се нормализира (`PagedResult.NormalizePage`). |
| **Неоторизиран достъп** | `[Authorize]` по подразбиране в `BaseController`, `[Authorize(Roles = "Administrator")]` за Admin зоната. |
| **Open redirect** | `LocalRedirect` при регистрация; филтърът за грешки пренасочва само към локални адреси. |
| **Пароли / акаунти** | ASP.NET Identity – хеширане на паролите, lockout след 5 грешни опита, изисквания за сложност, HttpOnly + Secure бисквитки, HTTPS + HSTS. |

---

## 🚨 Обработка на грешки

- `ServiceExceptionFilter` (глобален MVC филтър) превръща очакваните изключения от услугите в правилен резултат:
  - MVC: `EntityNotFoundException` → 404 страница, `UnauthorizedActionException` → 403 (Access denied), `BusinessRuleException` → пренасочване със съобщение.
  - API: JSON `{ "error": "..." }` със съответния статус код.
- `UseStatusCodePagesWithReExecute("/Error/{0}")` показва **собствена 404 страница** (и страници за 400/403).
- `UseExceptionHandler("/Error/500")` показва **собствена 500 страница** (в Production). Неочакваната грешка се логва. Страницата използва минимален layout без заявки към базата, така че се показва дори когато базата е недостъпна.
- В контролерите бизнес грешките при попълване на форма се показват като `ModelState` грешки, без да се губят въведените данни.

> За да видите 500 страницата локално, стартирайте профила **„https (Production errors)“** от `launchSettings.json` или отворете директно `/Error/500`. 404 страницата се вижда на всеки несъществуващ адрес, напр. `/Meets/Details/99999`.

---

## 🌱 Начални данни (Seeding)

При стартиране приложението автоматично прилага миграциите (`Database.MigrateAsync()`) и пуска `ApplicationDbContextSeeder`, който изпълнява последователно (всеки seed-ър проверява дали данните вече съществуват – идемпотентно):

1. `RolesSeeder` – роли `Administrator` и `User`
2. `UsersSeeder` – 1 администратор + 3 потребители
3. `BrandsSeeder` – 15 марки
4. `CitiesSeeder` – 10 български града
5. `CarsSeeder` – 10 автомобила
6. `MeetsSeeder` – 13 срещи (11 предстоящи, 2 минали) + записвания
7. `CommentsSeeder` – коментари

### Демо акаунти

| Роля | Имейл | Парола |
|---|---|---|
| Administrator | `admin@carmeethub.bg` | `Admin123!` |
| User | `ivan@carmeethub.bg` | `User123!` |
| User | `maria@carmeethub.bg` | `User123!` |
| User | `georgi@carmeethub.bg` | `User123!` |

---

## 🚀 Инсталация и стартиране

### Изисквания

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server (LocalDB идва с Visual Studio 2022) или SQL Server Express/Developer
- Visual Studio 2022 или JetBrains Rider

### Стъпки

1. **Клонирайте хранилището**
   ```bash
   git clone <url-на-хранилището>
   cd CarMeetHub
   ```

2. **Connection string** – по подразбиране се използва LocalDB (`src/CarMeetHub.Web/appsettings.json`):
   ```json
   "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=CarMeetHub;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
   ```
   При нужда го сменете, напр. за SQL Express: `Server=.\\SQLEXPRESS;Database=CarMeetHub;...`

3. **Създайте миграцията** (ако папката `src/CarMeetHub.Data/Migrations` липсва):

   *Visual Studio – Package Manager Console* (Default project: `CarMeetHub.Data`, Startup project: `CarMeetHub.Web`):
   ```powershell
   Add-Migration InitialCreate
   ```

   *или .NET CLI:*
   ```bash
   dotnet tool install --global dotnet-ef
   dotnet ef migrations add InitialCreate --project src/CarMeetHub.Data --startup-project src/CarMeetHub.Web
   ```

4. **Стартирайте** приложението (F5 във Visual Studio или):
   ```bash
   dotnet run --project src/CarMeetHub.Web
   ```
   Базата данни се създава и попълва автоматично при първото стартиране.

5. Отворете `https://localhost:7155` и влезте с някой от демо акаунтите.

---

## 🧪 Тестове и покритие

Проектът `tests/CarMeetHub.Services.Tests` съдържа **unit тестове с xUnit** за всички услуги. Всеки тест работи с отделна **EF Core InMemory** база (`ServiceTestBase`), попълнена с малък, предварително известен набор от данни, така че тестовете са независими един от друг.

| Тестов клас | Какво покрива |
|---|---|
| `MeetServiceTests` | търсене, филтри, сортиране, странициране, детайли, права, създаване/редакция/изтриване, записване/отписване (пълна среща, минала среща, организатор, двойно записване), админ модерация и възстановяване |
| `CarServiceTests` | търсене, филтър по марка, гараж, CRUD, права на собственик/администратор, невалидна марка, година в бъдещето |
| `CommentServiceTests` | права за изтриване, меко изтриване, XSS текст се пази като обикновен текст, несъществуваща среща/потребител |
| `BrandServiceTests`, `CityServiceTests` | CRUD, уникалност без значение от регистъра, забрана за изтриване при свързани данни |
| `UserServiceTests` | списък и търсене, даване/отнемане на администраторски права, забрана да премахнете собствените си права (с реален `UserManager` върху InMemory база) |
| `StatisticsServiceTests` | броячи на таблото |
| `ViewModelLogicTests` | `PagedResult`, `[FutureDate]`, `[NotInFutureYear]` |

Тестовете покриват всички публични методи на услугите, включително грешните сценарии – целта е над **65%** покритие на бизнес логиката (изискване на заданието).

### Стартиране на тестовете

```bash
dotnet test
```

### Измерване на покритието

```bash
dotnet test --collect:"XPlat Code Coverage"
```
Резултатът (`coverage.cobertura.xml`) се записва в `tests/CarMeetHub.Services.Tests/TestResults/`. За HTML отчет:
```bash
dotnet tool install -g dotnet-reportgenerator-globaltool
reportgenerator -reports:"tests/**/coverage.cobertura.xml" -targetdir:"coverage-report" -assemblyfilters:"+CarMeetHub.Services"
```
Във Visual Studio Enterprise / Rider може да се използва и вграденият инструмент за Code Coverage.

---

## 🎨 Дизайн решения

- **Тъмна „автомобилна“ тема** върху Bootstrap 5.3 (`data-bs-theme="dark"`) с оранжев акцент, градиентни банери според типа на срещата и иконки от Bootstrap Icons. Адаптивен дизайн за телефон, таблет и десктоп. Всички библиотеки са локални (`wwwroot/lib`) – сайтът работи и без интернет.
- **Услугите връщат View модели** (проекции с `Select`), а не entity-та – заявките изтеглят само нужните колони, а изгледите не зависят от модела на базата.
- **Soft delete** за срещи и коментари – администраторът може да възстанови изтрита среща; глобалният филтър гарантира, че изтритите записи никъде не „изтичат“.
- **Един общ partial за странициране** (`_Pagination`), който запазва всички текущи филтри от query string-а.
- **Организаторът не се брои за участник** – той присъства автоматично; местата са само за записалите се.
- **AJAX само там, където подобрява UX** – коментарите се зареждат, добавят и трият без презареждане; останалите действия са класически форми (работят и без JavaScript).
- **Централизирана обработка на грешки** с exception filter вместо `try/catch` във всеки action.
- **Константите и съобщенията** са изнесени в `CarMeetHub.Common`, за да няма „магически“ числа и низове.

---

## 📸 Екранни снимки

> Добавете снимки в папка `docs/screenshots/` и ги реферирайте тук, например:

| Начална страница | Срещи | Детайли и коментари |
|---|---|---|
| ![Home](docs/screenshots/home.png) | ![Meets](docs/screenshots/meets.png) | ![Details](docs/screenshots/details.png) |

| Моят гараж | Админ табло | 404 |
|---|---|---|
| ![Garage](docs/screenshots/garage.png) | ![Admin](docs/screenshots/admin.png) | ![404](docs/screenshots/404.png) |

---

## 📂 Структура на решението

```
CarMeetHub/
├── CarMeetHub.sln
├── README.md
├── src/
│   ├── CarMeetHub.Common/
│   ├── CarMeetHub.Data.Models/
│   │   ├── Common/          (BaseEntity, BaseDeletableEntity, IAuditInfo, IDeletableEntity)
│   │   └── Enums/           (MeetType)
│   ├── CarMeetHub.Data/
│   │   ├── Configurations/  (Fluent API)
│   │   ├── Seeding/
│   │   └── Migrations/      (генерира се – виж „Инсталация“)
│   ├── CarMeetHub.Web.ViewModels/
│   ├── CarMeetHub.Services/
│   │   ├── Contracts/
│   │   ├── Implementations/
│   │   └── Exceptions/
│   └── CarMeetHub.Web/
│       ├── Areas/Admin/     (Controllers, Views)
│       ├── Areas/Identity/  (Register)
│       ├── Controllers/
│       ├── Infrastructure/  (Extensions, Filters)
│       ├── Views/
│       └── wwwroot/         (css, js, lib, img)
└── tests/
    └── CarMeetHub.Services.Tests/
```

---

## 📄 Лиценз

Проектът е създаден с образователна цел за SoftUni. Използваните библиотеки (Bootstrap, Bootstrap Icons, jQuery, jQuery Validation) са с MIT лиценз – виж файловете `LICENSE` в `wwwroot/lib`.
