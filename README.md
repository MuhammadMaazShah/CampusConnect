# CampusConnect – Campus Lost & Found Management System

A web-based platform that helps university students report, discover, and recover lost belongings through a centralized campus lost and found system.

\<p align="center">
&#x20; \<strong>Built with ASP.NET Core MVC · Entity Framework Core · SQL Server\</strong>
\</p>

---

## Overview

CampusConnect is a university-focused Lost and Found Management System designed to make recovering misplaced belongings more organized and accessible.

Traditional campus lost and found processes often depend on informal announcements, social media groups, or word of mouth. CampusConnect provides a centralized platform where students can report lost and found items, browse listings, submit claims, and communicate through the system.

The platform also includes administrative functionality to support item management, claims processing, and secure access to system features.

## Key Features

- **Lost Item Reporting:** Submit reports for belongings lost on campus.
- **Found Item Reporting:** Publish details of items discovered on campus.
- **Item Discovery:** Browse available listings to identify potentially matching belongings.
- **Claims Management:** Submit and manage claims for lost items.
- **Administrative Controls:** Provide administrative management and role-based access.
- **Messaging:** Support communication between users through the platform.
- **Notifications:** Keep users informed about relevant system activity.
- **Image Uploads:** Attach images to item reports.
- **Security:** Include role-based access controls and security-related tests.
- **Automated Testing:** Test important application workflows and access-control behavior.

## Application Screenshots

### Home Page
![CampusConnect Home](docs/screenshots/home.png)

### Lost Items
![Lost Items](docs/screenshots/lost-items.png)

### Found Items
![Found Items](docs/screenshots/found-items.png)

### Claims Management
![Claims Management](docs/screenshots/claims-management.png)

### Admin Dashboard
![Admin Dashboard](docs/screenshots/admin-dashboard.png)



## Technology Stack

| Technology            | Purpose                                           |
| --------------------- | ------------------------------------------------- |
| C#                    | Primary programming language                      |
| ASP.NET Core MVC      | Backend web application framework                 |
| Entity Framework Core | Object-relational mapping and database operations |
| SQL Server LocalDB    | Development database                              |
| Razor Views           | Server-rendered user interface                    |
| HTML5                 | Page structure                                    |
| CSS3                  | Styling and responsive layouts                    |
| JavaScript            | Client-side functionality                         |
| .NET Testing Tools    | Automated application testing                     |
| Git & GitHub          | Version control and source code management        |

## Project Architecture

CampusConnect follows the Model-View-Controller (MVC) architectural pattern. The solution separates request handling, application logic, data access, and user interface responsibilities.

### Architecture Responsibilities

| Component      | Responsibility                                            |
| -------------- | --------------------------------------------------------- |
| Controllers    | Handle HTTP requests and coordinate application workflows |
| Models         | Represent application entities and data                   |
| Data           | Manage database context and data access                   |
| Services       | Contain reusable application and business logic           |
| ViewModels     | Transfer structured data between controllers and views    |
| Views          | Render the user interface using Razor                     |
| Helpers        | Provide reusable supporting functionality                 |
| ViewComponents | Encapsulate reusable UI components                        |
| Migrations     | Track database schema changes                             |
| Tests          | Verify important application behavior                     |

### Repository Structure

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
├── docs/
│   └── screenshots/
│       ├── home.png
│       ├── pic-3.png
│       ├── pic-4.png
│       ├── pic-5.png
│       └── pic-6.png
│
└── README.md
```

## Getting Started

Follow these steps to run CampusConnect locally.

### Prerequisites

Make sure you have installed:

- .NET SDK compatible with the project's target framework.
- Visual Studio or Visual Studio Code.
- SQL Server LocalDB.
- Git.
- Entity Framework Core CLI tools (for database migrations).

### 1. Clone the Repository

```bash
git clone https://github.com/MuhammadMaazShah/CampusConnect.git
```

### 2. Navigate to the Project

```bash
cd CampusConnect
```

### 3. Restore Dependencies

```bash
dotnet restore CampusConnect/CampusConnect.csproj
```

### 4. Configure the Database

Open:

```text
CampusConnect/appsettings.json
```

Configure the `DefaultConnection` connection string for your local SQL Server LocalDB installation.

The current development configuration uses:

```text
(localdb)\MSSQLLocalDB
```

Ensure SQL Server LocalDB is installed and running on your machine.

### 5. Apply Database Migrations

Run:

```bash
dotnet ef database update --project CampusConnect/CampusConnect.csproj --startup-project CampusConnect/CampusConnect.csproj
```

This applies the available Entity Framework Core migrations to your configured database.

### 6. Run the Application

```bash
dotnet run --project CampusConnect/CampusConnect.csproj
```

Open the local address displayed in the terminal to access the application.

## Running Tests

To execute the automated test project, run:

```bash
dotnet test CampusConnect.Tests/CampusConnect.Tests.csproj
```

The test project includes coverage for important application behavior, including administrative role security and claim workflow services.

## Future Enhancements

Potential areas for future development include:

- Improved lost and found item matching.
- More advanced search and filtering.
- Enhanced notification functionality.
- Further improvements to mobile responsiveness.
- Administrative reporting and analytics.
- Additional integration and end-to-end tests.

## Contributors

Developed as a university group project by:

- Muhammad Maaz Shah


## License

No open-source license has currently been specified. All rights are reserved by the project owners unless a license is added.

## Project Demo

Watch the complete CampusConnect application demonstration:

[▶ Watch CampusConnect Demo](docs/videos/CampusConnect-Demo.mp4)

---

\<p align="center">   \<strong>CampusConnect\</strong>\<br/>   Making campus lost and found management more organized. \</p>
