# CampusConnect – Campus Lost & Found System

ASP.NET Core 8 MVC · C# · Entity Framework Core · SQL Server · Bootstrap 5

## 1. Setup

**Requirements:** .NET 8 SDK and SQL Server (LocalDB is suitable for development). You can open `CampusConnect\CampusConnect.csproj` in Visual Studio or run the app from the command line.

1. Configure `ConnectionStrings:DefaultConnection` in `CampusConnect\appsettings.json` for your SQL Server.
2. Restore and run the project. At startup, EF Core applies the included migrations; the existing database schema is upgraded additively and category records are seeded. Existing user and report records are retained.
3. Register a student account through the site. No demo users or passwords are created.

Back up an existing database before deploying schema changes. The default connection uses SQL Server LocalDB.

### Administrator account

The existing account with email `syedmaazshah01@gmail.com` is the sole administrator. At startup, the app promotes that account and resets every other account role to Student without changing passwords or other user data. Register/sign in using that existing account; no administrator password or bootstrap credentials are configured. New accounts are always students, and administrator role assignment is not available through the UI.

Optionally set `CampusConnect__UniversityEmailDomain` to restrict registration to that email domain. This is a domain restriction only; mailbox ownership verification is not configured. Configure an email provider separately if email verification is required.

Run the focused automated tests with `dotnet test .\CampusConnect.Tests\CampusConnect.Tests.csproj`.

## 2. Project structure

```
CampusConnect/
├── Program.cs                     App startup, cookie authentication, migration application
├── Models/                        EF Core entities and workflow statuses
├── Data/                          DbContext, category seeding, additive migrations
├── Services/                      Matching, notifications, and claim state transitions
├── Controllers/                   Account, item, claim, messaging, notification, and admin actions
├── ViewModels/                    Validated form and page models
├── Views/                         MVC Razor pages and shared layout
└── wwwroot/                       Local Bootstrap assets, site CSS/JS, and uploaded images
CampusConnect.Tests/               Automated claim workflow tests
```

## 3. How the requirements map to code

| Requirement | Where |
|---|---|
| Register / login / roles | `AccountController`, cookie auth in `Program.cs`, exclusive role-and-email authorization policy on `AdminController`; passwords hashed with `PasswordHasher` |
| Report lost/found with image, category, date, location | `ItemsController.Create`, `Views/Items/_ItemForm.cshtml` |
| Dashboard with statistics | `DashboardController` (student), `AdminController.Index` (admin, Chart.js charts) |
| Search and filtering | `ItemsController.Index` – LINQ `Where` chain + paging |
| Smart matching | `MatchingService` – score out of 100 (see below) |
| Claim and verification | `ClaimsController`, `AdminController`, and `ClaimWorkflowService`; approval waits for a separate return confirmation |
| Secure contact | Authenticated item-scoped messages; private contact details are not shown on public reports |
| Admin management | `AdminController` – users, report approval/rejection, claims, categories, moderation, and audit history |
| In-app notifications | `NotificationService`, notification bell, and `NotificationsController` |
| CRUD | User-owned reports, claims, messages, admin-managed categories, and user administration |
| Validation | ViewModel validation plus server-side checks for authorization, images, and report inputs |

## 4. The matching algorithm (explain this in your demo)

A lost item is compared with every open found item (and vice versa), reported by someone else. Score out of 100:

| Rule | Points |
|---|---|
| Same category | 30 |
| Shared keywords in title + description (stop-words removed) | up to 40 |
| Shared words in location | up to 15 |
| Found on/just after the day it was lost | up to 15 |

Matches with score ≥ 40 are shown on the item page; matches ≥ 50 create notifications for **both** people when a report is submitted.

## 5. End-to-end workflow

1. Register separate student accounts and sign in.
2. Submit lost and found reports; matching reports are scored and matching users receive notifications.
3. The owner submits a claim with identifying proof. The finder or an administrator reviews it.
4. Approval marks the claim as approved and awaiting handoff; the finder or an administrator confirms the return to complete the claim and resolve the item.
5. Use authenticated item messages for contact. Administrators can review moderation reports and audit records.

## 6. Operational notes

* Migrations are applied at startup with `Database.Migrate()`. `DbSeeder` seeds categories only; user and report data are not fabricated.
* University email-domain restriction is optional. Actual email verification requires a separately configured email provider and is not included.
* Bootstrap, Bootstrap Icons, jQuery validation, and Chart.js assets are served locally from `wwwroot/lib`; runtime styling and scripts do not depend on a CDN.
