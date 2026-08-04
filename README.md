
# Employee Management System

## Project Banner

**Employee Management System** — A lightweight employee management web application for internal HR use. Manage employees, departments, designations and employee types with an admin UI.

## Project Overview

This repository contains an ASP.NET Core MVC web application that provides a simple Employee Management System. The application offers authenticated access (cookie-based) and an admin-only area to perform CRUD operations on employees. It is intended for small teams or as a learning project to demonstrate full-stack .NET web development with Entity Framework Core and server-rendered Razor views.

## Project Highlights

- Employee CRUD: create, read, update, delete employees (Employees controller and views)
- Filters, paging and search on the employee list
- Departments, Designations and Employee Types modeled and seeded via EF Core migrations
- Server-side validation using data annotations and custom validators (ViewModels)
- Authentication using cookie authentication (temporary admin login)
- Service layer (EmployeeService) encapsulates business/data access logic
- Dashboard with basic metrics (Home controller)

## 📸 Application Screenshots

### Login

![Login](screenshots/login.png)

### Dashboard

![Dashboard - Part 1](screenshots/dashboard.png)

![Dashboard - Part 2](screenshots/dashboard1.png)

### Employee List

![Employee List](screenshots/employeelist.png)

### Create Employee

![Create Employee](screenshots/create.png)

### Update Employee

![Update Employee](screenshots/update.png)

### Employee Details

![Employee Details](screenshots/details.png)

### Delete Employee

![Delete Employee](screenshots/delete.png)


## System Architecture

```mermaid
graph LR
  Browser -->|requests| Controllers
  Controllers -->|use| Services
  Services -->|use| ApplicationDbContext
  ApplicationDbContext -->|EF Core| SQLServer[(SQL Server)]
  Controllers --> Views
  Views --> Browser
```

## Application Workflow

```mermaid
flowchart TD
  A[User opens app] --> B{Authenticated?}
  B -- No --> C[Login (AccountController)]
  B -- Yes --> D[Home Dashboard]
  D --> E[Employee List (Admin only)]
  E --> F[Create/Edit/Delete Employee]
  F --> G[EmployeeService -> ApplicationDbContext]
  G --> H[SQL Server]
```

## Database ER Diagram

```mermaid
erDiagram
	DEPARTMENTS {
		int Id PK
		string Name
		bool IsActive
	}
	DESIGNATIONS {
		int Id PK
		string Name
		int DepartmentId FK
		bool IsActive
	}
	EMPLOYEETYPES {
		int Id PK
		string Name
		bool IsActive
	}
	EMPLOYEES {
		int Id PK
		string FullName
		string Email
		int DepartmentId FK
		int DesignationId FK
		DateTime HireDate
		DateTime DateOfBirth
		int EmployeeTypeId FK
		string Gender
		decimal Salary
	}

	DEPARTMENTS ||--o{ DESIGNATIONS : has
	DEPARTMENTS ||--o{ EMPLOYEES : has
	DESIGNATIONS ||--o{ EMPLOYEES : referenced_by
	EMPLOYEETYPES ||--o{ EMPLOYEES : has
```

## Technology Stack

| Component | Implementation |
|---|---|
| Framework | ASP.NET Core (net10.0) |
| Language | C# |
| ORM | Entity Framework Core 10.0.8 |
| Database | Microsoft SQL Server (configured via ConnectionStrings:Default) |
| Frontend | Razor Views + Bootstrap (bundled under wwwroot/lib/bootstrap) |
| IDE | Visual Studio 2026 (recommended) |
| Package manager | dotnet CLI / NuGet |

## Folder Structure

```
EmployeePortal/
├─ Controllers/           # MVC controllers (Account, Home, Employee)
├─ Data/                  # ApplicationDbContext and migrations
├─ Migrations/            # EF Core migrations + seed data
├─ Models/                # Domain models (Employee, Department, Designation, EmployeeType)
├─ Services/              # Business logic (EmployeeService)
├─ ViewModels/            # View models and validation
├─ Views/                 # Razor views
├─ wwwroot/               # Static assets (css/js/lib)
├─ appsettings.json       # Configuration (ConnectionStrings)
├─ EmployeePortal.csproj  # Project file (net10.0)
└─ README.md
```

## Features

| Feature | Implemented |
|---|---:|
| Authentication (cookie-based) | ✅ (AccountController with temp admin login)
| Authorization (role-based) | ✅ ([Authorize(Roles = "Admin")] on EmployeeController)
| Employee CRUD | ✅ (EmployeeController + Views + EmployeeService)
| Server-side validation | ✅ (DataAnnotations + custom validators in EmployeeCreateUpdateViewModel)
| Filtering & pagination | ✅ (List action with search, filters, pageSize/pageNumber)
| Departments / Designations / Employee Types | ✅ (Models + seeded migration data)
| EF Core migrations and seed data | ✅ (Migrations folder)

## Installation

Prerequisites: .NET 10 SDK, SQL Server or LocalDB, optional Visual Studio 2026.

Clone the repository:

```powershell
git clone https://github.com/Purniimaa/EmployeeManagement.git
cd EmployeePortal
```

Restore and build:

```powershell
dotnet restore
dotnet build
```

## Database Setup

The app is configured to use SQL Server via the connection string in `appsettings.json` (key: ConnectionStrings:Default). By default it points to:

```
Server=localhost\SQLEXPRESS;Database=EmployeePortal;Trusted_Connection=True;TrustServerCertificate=True;
```

Adjust the connection string to match your environment.

Apply EF Core migrations (ensure dotnet-ef is available):

```powershell
dotnet tool install --global dotnet-ef --version 10.0.8
dotnet ef database update --project EmployeePortal
```

If you run the web project and the database does not exist, running the migration command above will create the database and seed Departments, Designations, EmployeeTypes and some sample Employees.

## Running the Application

Visual Studio:

- Open `EmployeePortal.slnx` in Visual Studio 2026 and start debugging (F5) or Run without debugging (Ctrl+F5).

dotnet CLI:

```powershell
dotnet run --project EmployeePortal
```

## Demo Login

For testing purposes, use the following credentials:

- **Username:** `admin`
- **Password:** `Admin@123`

After login, the Home dashboard is available to authenticated users and the Employee management pages are restricted to Admin role.

## Validation

- Model-level validation uses DataAnnotations on domain models and ViewModels (e.g., [Required], [StringLength], [EmailAddress], [Range]).
- EmployeeCreateUpdateViewModel implements custom validation methods for HireDate and DateOfBirth to enforce business rules (no future hire dates; DOB between 18 and 60 years).
- Validation is surfaced in Razor views through standard tag helpers and unobtrusive client validation (jQuery validation is present in wwwroot/lib).

## Security

- Cookie-based authentication is configured in `Program.cs` (LoginPath `/Account/Login`).
- AccountController implements a temporary administrative login that issues claims with role `Admin` and signs in using cookie auth. This is a demo approach — in production, integrate ASP.NET Core Identity or an external identity provider.
- ApplicationDbContext inherits from IdentityDbContext<IdentityUser>, so Identity schema is available if you later wire up the full Identity UI.
- EmployeeController is protected with [Authorize(Roles = "Admin")] to restrict management operations to admins.

## Responsive Design

- Bootstrap is included under `wwwroot/lib/bootstrap` and used by the shared layout (`Views/Shared/_Layout.cshtml`) to provide a responsive UI across screen sizes.
- Standard responsive grid classes and Bootstrap utilities are used by the Razor views.

## Future Enhancements

- Replace the temporary login with full ASP.NET Core Identity UI and proper password storage.
- Add unit and integration tests for services and controllers.
- Implement client-side dynamic behaviors (AJAX-based filtering, infinite scroll) for better UX.
- Add user management and RBAC (roles and permissions stored in DB).
- Add API endpoints for SPA or third-party integrations.

## Learning Outcomes

- Practical experience building an ASP.NET Core MVC application with EF Core.
- Implemented service layer patterns and server-side validation.
- Worked with EF Core migrations, seed data and relational modeling.

## 👩‍💻 Author

- **Name:** Purnimaa Lakha
- **GitHub:** https://github.com/Purniimaa
- **LinkedIn:** https://www.linkedin.com/in/purnima-lakha-2b36332a5/
- **Email:** purniimaa33@gmail.com

## License

This repository does not include an explicit license file. Add a LICENSE file (for example MIT) to clarify reuse terms.

---

⭐ If you found this project useful, consider giving it a star on GitHub.
