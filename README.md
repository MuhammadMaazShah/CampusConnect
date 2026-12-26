# CampusConnect – Campus Lost & Found Management System

A centralized web-based platform that helps university students report, discover, and recover lost belongings within their campus.

<p align="center">
  <strong>ASP.NET Core MVC · Entity Framework Core · SQL Server · C#</strong>
</p>

---

## Overview

CampusConnect is a university-focused Lost and Found Management System designed to simplify the process of recovering misplaced belongings.

Traditional campus lost and found processes often rely on informal announcements, social media groups, or word of mouth. CampusConnect provides a centralized platform where students can report lost and found items, browse listings, submit claims, and communicate through the system.

The platform also provides administrative functionality for managing reports, processing claims, and controlling access to system features.

## Key Features

- **Lost Item Reporting** – Submit reports for belongings lost on campus.
- **Found Item Reporting** – Publish details of items discovered on campus.
- **Item Discovery** – Browse available listings to identify potentially matching belongings.
- **Claims Management** – Submit and manage claims for lost items.
- **Administrative Controls** – Manage platform activities through role-based access.
- **Messaging** – Support communication between users.
- **Notifications** – Keep users informed about relevant system activity.
- **Image Uploads** – Attach images to lost and found reports.
- **Security** – Implement role-based access controls and security-related checks.
- **Automated Testing** – Test important application workflows and access-control behavior.

---

## Application Screenshots

Explore the CampusConnect interface:

### 1. Home Page
![CampusConnect Home](docs/screenshots/home.png)

### 2. Lost Items
![Lost Items](docs/screenshots/lost-items.png)

### 3. Found Items
![Found Items](docs/screenshots/found-items.png)

### 4. Claims Management
![Claims Management](docs/screenshots/claims-management.png)

### 5. Admin Dashboard
![Admin Dashboard](docs/screenshots/admin-dashboard.png)

---

## Technology Stack

| Technology | Purpose |
|---|---|
| C# | Primary programming language |
| ASP.NET Core MVC | Backend web application framework |
| Entity Framework Core | Object-relational mapping and database operations |
| SQL Server LocalDB | Development database |
| Razor Views | Server-rendered user interface |
| HTML5 | Web page structure |
| CSS3 | Styling and responsive layouts |
| JavaScript | Client-side functionality |
| .NET Testing Tools | Automated application testing |
| Git & GitHub | Version control and source code management |

---

## Project Architecture

CampusConnect follows the **Model-View-Controller (MVC)** architectural pattern. The application separates request handling, data access, business logic, and user interface responsibilities.

### Architecture Components

| Component | Responsibility |
|---|---|
| Controllers | Handle HTTP requests and coordinate application workflows |
| Models | Represent application entities and data |
| Data | Manage database context and data access |
| Services | Contain reusable business logic |
| ViewModels | Transfer structured data between controllers and views |
| Views | Render the user interface using Razor |
| Helpers | Provide reusable supporting functionality |
| ViewComponents | Encapsulate reusable UI components |
| Migrations | Track database schema changes |
| Tests | Verify important application behavior |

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
│   ├── screenshots/
│   │   ├── home.png
│   │   ├── lost-items.png
│   │   ├── found-items.png
│   │   ├── claims-management.png
│   │   └── admin-dashboard.png
│   │
│   └── videos/
│       └── CampusConnect-Demo.mp4
│
└── README.md
```

---

## Getting Started

Follow these instructions to run CampusConnect locally.

### Prerequisites

Ensure that the following tools are installed:

- .NET SDK compatible with the project's target framework.
- Visual Studio or Visual Studio Code.
- SQL Server LocalDB.
- Git.
- Entity Framework Core CLI tools.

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

Open the following file:

```text
CampusConnect/appsettings.json
```

Configure the `DefaultConnection` connection string for your local SQL Server LocalDB installation.

The current development environment uses:

```text
(localdb)\MSSQLLocalDB
```

Make sure SQL Server LocalDB is installed and available.

### 5. Apply Database Migrations

```bash
dotnet ef database update --project CampusConnect/CampusConnect.csproj --startup-project CampusConnect/CampusConnect.csproj
```

This applies the available Entity Framework Core migrations to your configured database.

### 6. Run the Application

```bash
dotnet run --project CampusConnect/CampusConnect.csproj
```

Open the local URL displayed in your terminal to access CampusConnect.

---

## Running Tests

Run the following command to execute the automated test project:

```bash
dotnet test CampusConnect.Tests/CampusConnect.Tests.csproj
```

The test project includes coverage for important application behavior, including administrative role security and claim workflow services.

---

## Project Demo

Watch the complete demonstration of the CampusConnect application:

**[▶ Watch CampusConnect Demo](docs/videos/CampusConnect-Demo.mp4)**

---

## Future Enhancements

Potential areas for future development include:

- Improved lost and found item matching.
- Advanced search and filtering capabilities.
- Enhanced notification functionality.
- Further improvements to mobile responsiveness.
- Administrative reporting and analytics.
- Additional integration and end-to-end tests.

---

## Contributors

Developed as a university group project by:

- **Muhammad Maaz Shah**
- **Ihsan Ali Khan**
- **Muhammad Naveed**

---

## License

No open-source license has currently been specified. All rights are reserved by the project owners unless a license is added.

---

<p align="center">
  <strong>CampusConnect</strong>
  <br>
  Making campus lost and found management more organized.
</p>