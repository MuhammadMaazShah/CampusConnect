# CampusConnect – Campus Lost & Found Management System

A web-based Lost and Found Management System designed to help university students and administrators report, discover, and recover lost belongings through a centralized platform.

## Overview

CampusConnect provides a structured way to manage lost and found items within a university campus. Instead of relying on informal announcements and scattered messages, users can report items, browse listings, and submit claims through a centralized system.

The platform also provides administrative functionality to support item management and a more organized recovery process.

## Key Features

- **Lost Item Reporting:** Report belongings that have been lost on campus.
- **Found Item Reporting:** Publish information about items found on campus.
- **Item Discovery:** Browse reported items and identify potential matches.
- **Claims Management:** Submit and manage claims for lost belongings.
- **Administrative Controls:** Support administrative management and role-based security.
- **Messaging:** Facilitate communication within the platform.
- **Notifications:** Keep users informed about relevant system activity.
- **Image Uploads:** Support item images.
- **Automated Testing:** Includes tests for important application workflows and security behavior.

## Technology Stack

| Technology | Purpose |
|---|---|
| C# | Primary programming language |
| ASP.NET Core MVC | Web application framework |
| Entity Framework Core | Database access and ORM |
| SQL Server LocalDB | Development database |
| Razor Views | Server-rendered user interface |
| HTML, CSS, JavaScript | Frontend development |
| xUnit / .NET testing tools | Automated testing |

## Project Architecture

The solution follows an ASP.NET Core MVC structure with separate responsibilities for application components.

```text
CampusConnect/
│
├── CampusConnect.slnx
│
├── CampusConnect/
│   ├── Controllers/
│   ├── Data/
│   ├── Helpers/
│   ├── Services/
│   ├── ViewComponents/
│   ├── ViewModels/
│   ├── Views/
│   ├── wwwroot/
│   ├── Migrations/
│   ├── Program.cs
│   ├── appsettings.json
│   └── CampusConnect.csproj
│
├── CampusConnect.Tests/
│   ├── AdminRoleSecurityTests.cs
│   ├── ClaimWorkflowServiceTests.cs
│   └── CampusConnect.Tests.csproj
│
└── README.md
```

### Architecture Responsibilities

- **Controllers:** Handle incoming requests and coordinate application workflows.
- **Models and Data:** Represent application data and database operations.
- **Services:** Contain application and business logic.
- **ViewModels:** Transfer structured data between controllers and views.
- **Views:** Render the user interface using Razor.
- **Helpers:** Provide reusable application functionality.
- **Migrations:** Track database schema changes.
- **Tests:** Verify important application behavior.

## Getting Started

### Prerequisites

Install the following:

- .NET SDK compatible with the project's target framework.
- Visual Studio or Visual Studio Code.
- SQL Server LocalDB.
- Git.

### 1. Clone the Repository

```bash
git clone https://github.com/MuhammadMaazShah/CampusConnect.git
```

### 2. Open the Project

```bash
cd CampusConnect
```

### 3. Restore Dependencies

```bash
dotnet restore CampusConnect/CampusConnect.csproj
```

### 4. Configure the Database

Open:

`CampusConnect/appsettings.json`

Configure the `DefaultConnection` connection string for your local SQL Server LocalDB instance.

The existing development configuration uses:

```text
(localdb)\MSSQLLocalDB
```

Make sure SQL Server LocalDB is installed and available on your machine.

### 5. Apply Database Migrations

If the Entity Framework Core CLI is installed and the project's migrations are configured:

```bash
dotnet ef database update --project CampusConnect/CampusConnect.csproj --startup-project CampusConnect/CampusConnect.csproj
```

### 6. Run the Application

```bash
dotnet run --project CampusConnect/CampusConnect.csproj
```

Open the local URL displayed in your terminal.

## Running Tests

Run the automated tests using:

```bash
dotnet test CampusConnect.Tests/CampusConnect.Tests.csproj
```

## Screenshots

Screenshots of the application will be added here.

| Application Area | Screenshot |
|---|---|
| Home / Dashboard | `docs/screenshots/home.png` |
| Lost Items | `docs/screenshots/lost-items.png` |
| Found Items | `docs/screenshots/found-items.png` |
| Claims Management | `docs/screenshots/claims.png` |
| Admin Dashboard | `docs/screenshots/admin.png` |

## Project Structure

The repository contains two main projects:

- **CampusConnect:** Main ASP.NET Core MVC application.
- **CampusConnect.Tests:** Automated test project.

## Future Improvements

Potential future enhancements include:

- Improved item matching and search.
- More advanced notification functionality.
- Better mobile responsiveness.
- Enhanced reporting and analytics.
- Additional automated integration tests.

## Contributors

Developed as a university group project.

## License

No open-source license has currently been specified. All rights are reserved by the project owners unless a license is added.
