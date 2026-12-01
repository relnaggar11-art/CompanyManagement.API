# Company Management System API

A clean, simple REST API built with ASP.NET Core 8 Web API, Entity Framework Core 8 (SQL Server), ASP.NET Core Identity, JWT Bearer Authentication, and Swagger.

## Requirements

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0) (or newer SDK with .NET 8 targeting pack)
- SQL Server or SQL Server Express LocalDB
- EF Core CLI tools (included via local tool manifest `dotnet-tools.json` — run `dotnet tool restore` — or install globally: `dotnet tool install --global dotnet-ef --version 8.0.11`)

## Setup

### 1. Connection String

`appsettings.json` defaults to SQL Server LocalDB:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=CompanyManagementDb;Trusted_Connection=True;TrustServerCertificate=True"
}
```

Override it via `appsettings.Development.json`, user secrets (`ConnectionStrings:DefaultConnection`), or environment variables (`ConnectionStrings__DefaultConnection`) if using another SQL Server instance.

### 2. Configure Secrets (`dotnet user-secrets`)

Do **not** store real secrets in `appsettings.json`. Initialize and configure user secrets in the project directory:

```bash
dotnet user-secrets init
dotnet user-secrets set "Jwt:Key" "ReplaceThisWithARandomSecretKeyAtLeast32CharsLong!"
dotnet user-secrets set "SeedUsers:AdminEmail" "admin@company.local"
dotnet user-secrets set "SeedUsers:AdminPassword" "AdminPass123!"
dotnet user-secrets set "SeedUsers:EmployeeEmail" "employee@company.local"
dotnet user-secrets set "SeedUsers:EmployeePassword" "EmployeePass123!"
```

For non-development environments, pass the JWT key via the `Jwt__Key` environment variable (minimum 32 characters). The application validates `Jwt:Key` on startup and fails fast if it is missing or shorter than 32 characters.

### 3. Apply Migrations & Run

```bash
dotnet tool restore
dotnet tool run dotnet-ef database update
dotnet run
```

In `Development`, the app automatically applies pending migrations on startup, creates the `Admin` and `Employee` roles, seeds the configured users (skipping with a warning if `SeedUsers` values are empty), and seeds two sample departments (`Engineering`, `Human Resources`) if the `Departments` table is empty.

Swagger UI is available in Development at:
- `http://localhost:5057/swagger`

Click **Authorize** in Swagger UI and paste the JWT token returned by `POST /api/auth/login`.

## Endpoints & Authorization

### Authentication (`/api/auth`)

| Method | Route | Role | Description |
| ------ | ----- | ---- | ----------- |
| `POST` | `/api/auth/register` | Public (`AllowAnonymous`) | Registers a user and always assigns the `Employee` role |
| `POST` | `/api/auth/login` | Public (`AllowAnonymous`) | Authenticates credentials and returns JWT token + roles |

### Departments (`/api/departments`)

| Method | Route | Role | Description |
| ------ | ----- | ---- | ----------- |
| `GET` | `/api/departments` | `Admin`, `Employee` | List all departments with `EmployeesCount` |
| `GET` | `/api/departments/{id}` | `Admin`, `Employee` | Get department by ID |
| `POST` | `/api/departments` | `Admin` | Create a new department (`201 Created`) |
| `PUT` | `/api/departments/{id}` | `Admin` | Update an existing department |
| `DELETE` | `/api/departments/{id}` | `Admin` | Delete a department (blocked with `409` if it still has employees) |

### Employees (`/api/employees`)

| Method | Route | Role | Description |
| ------ | ----- | ---- | ----------- |
| `GET` | `/api/employees` | `Admin`, `Employee` | List employees (optional `?minSalary=...&maxSalary=...`) |
| `GET` | `/api/employees/{id}` | `Admin`, `Employee` | Get employee by ID |
| `GET` | `/api/employees/search?name=...` | `Admin`, `Employee` | Search employees whose `FullName` contains `name` |
| `GET` | `/api/employees/department/{departmentId}` | `Admin`, `Employee` | List employees in a department (`404` if department does not exist) |
| `POST` | `/api/employees` | `Admin` | Create an employee (`201 Created`) |
| `PUT` | `/api/employees/{id}` | `Admin` | Update an employee |
| `DELETE` | `/api/employees/{id}` | `Admin` | Delete an employee (`204 No Content`) |

## Testing Admin & Employee Accounts

- **Employee account**: Either register a new user via `POST /api/auth/register` (which always assigns the `Employee` role) or log in using the seeded `SeedUsers:EmployeeEmail` / `SeedUsers:EmployeePassword`.
- **Admin account**: Log in via `POST /api/auth/login` using the `SeedUsers:AdminEmail` / `SeedUsers:AdminPassword` credentials configured via `dotnet user-secrets`.

## Using the Postman Collection

1. Open Postman and click **Import**.
2. Import both files from the `postman/` folder:
   - `postman/CompanyManagement.postman_collection.json`
   - `postman/CompanyManagement.postman_environment.json`
3. Select the **Company Management Local** environment in the top-right dropdown.
4. Edit the environment values for `AdminEmail`, `AdminPassword`, `EmployeeEmail`, and `EmployeePassword` to match the values you set in `dotnet user-secrets` (and verify `BaseUrl` is `http://localhost:5057`).
5. Run the collection using **Collection Runner** (requests are ordered to test registration, login, 401/403 authorization, Admin CRUD lifecycle, validation 400s, 404s, department delete restriction, and response secret checks). Login requests automatically save the JWT into the `Token` environment variable.
