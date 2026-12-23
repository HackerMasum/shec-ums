# UniCore

**University Management System**

Design and Development of UniCore: A Modular Cross-Platform
University Management System Using .NET MAUI and Clean Architecture.

## Overview

UniCore is an institution-independent university management
system designed to integrate academic and administrative
operations within a unified software platform.

The application follows a modular architecture that supports
incremental development, maintainability, and future expansion.

## Development Status

- Version: 0.1.0-alpha
- Stage: MVP development
- Primary development platform: Windows
- Architecture: Clean Architecture / Modular Monolith

The authentication foundation, student management API,
database infrastructure, and desktop workspace are implemented.

Several management modules remain under development.
Cross-platform compatibility beyond Windows has not yet
been fully validated.

## Technology Stack

| Component | Technology |
| --- | --- |
| Programming language | C# |
| Runtime | .NET 10 |
| Client application | .NET MAUI |
| Backend | ASP.NET Core Web API |
| ORM | Entity Framework Core |
| Database | PostgreSQL |
| Database provider | Npgsql |
| Authentication | ASP.NET Core Identity and JWT |
| Testing | xUnit |
| Version control | Git and GitHub |
| Continuous integration | GitHub Actions |

## System Architecture

UniCore follows Clean Architecture with clearly separated
domain, application, infrastructure, and presentation layers.

```text
UniCore.App
    |
    | HTTP / JSON
    v
UniCore.Api
    |
    v
UniCore.Application
    |
    v
UniCore.Domain

UniCore.Infrastructure
    |
    | Entity Framework Core / Npgsql
    v
PostgreSQL
```

The infrastructure layer implements persistence abstractions
and is configured through the API composition root.

## Repository Structure

```text
UniCore/
|-- .github/
|   `-- workflows/
|-- src/
|   |-- UniCore.Api/
|   |-- UniCore.App/
|   |-- UniCore.Application/
|   |-- UniCore.Domain/
|   `-- UniCore.Infrastructure/
|-- tests/
|   |-- UniCore.Application.Tests/
|   `-- UniCore.Domain.Tests/
|-- Directory.Build.props
|-- README.md
`-- UniCore.sln
```

### Project Responsibilities

| Project | Responsibility |
| --- | --- |
| UniCore.Domain | Domain entities and business rules |
| UniCore.Application | Use cases, contracts and application services |
| UniCore.Infrastructure | Persistence, repositories and identity infrastructure |
| UniCore.Api | REST endpoints, authentication and application configuration |
| UniCore.App | Client UI, navigation, session management and API integration |
| UniCore.Domain.Tests | Domain unit tests |
| UniCore.Application.Tests | Application service unit tests |

## Implemented Features

### Authentication and Security

- User authentication
- JWT-based access control
- Refresh token rotation
- Role-based authorization
- Secure client session storage
- Remember-me functionality
- Sign-out and session invalidation
- Authentication rate limiting

### Student Management Backend

- Student registration
- Student record retrieval
- Student record updates
- Student record deletion
- Student number uniqueness validation
- Input validation
- Authorized REST endpoints

### Desktop Application

- UniCore branding
- Responsive login interface
- Authenticated workspace
- Role-based navigation
- Expandable and collapsible sidebar
- Navigation icons
- Windows window placement
- Session restoration

### Infrastructure

- PostgreSQL database integration
- Entity Framework Core migrations
- Repository implementations
- Dependency injection
- API and database health endpoints
- Automated domain and application tests
- Backend continuous integration

## MVP Roadmap

| Module | Current status |
| --- | --- |
| Authentication and Security | Core implemented |
| Dashboard | Workspace foundation implemented |
| Student Management | Backend implemented; UI pending |
| Academic Management | Planned |
| Users and Roles | Authorization foundation implemented |
| Institution Settings | Planned |

## Future Development

The following features are outside the immediate MVP scope:

- Faculty management
- Student enrollment workflows
- Attendance management
- Examinations and results
- Fees and accounts
- Library management
- Notices and announcements
- Student and teacher portals
- Advanced reporting and audit logs
- Multi-institution deployment

## Development Requirements

- .NET 10 SDK
- .NET MAUI workload for the target platform
- Windows development environment for the desktop client
- PostgreSQL
- Git
- Visual Studio or another compatible development environment

## Getting Started

Clone the repository from its current GitHub location:

```powershell
git clone https://github.com/HackerMasum/shec-ums.git
cd shec-ums
```

Restore local .NET tools:

```powershell
dotnet tool restore
```

Build the backend:

```powershell
dotnet build src/UniCore.Api/UniCore.Api.csproj
```

Build the Windows desktop client:

```powershell
dotnet build src/UniCore.App/UniCore.App.csproj -f net10.0-windows10.0.19041.0
```

## Database Configuration

The current development database retains its original internal
name and database roles for backward compatibility.

The existing connection string configuration key is:

```text
ConnectionStrings:ShECUms
```

For a new authorized development environment, configure the
database connection and JWT signing key through .NET User
Secrets or another appropriate secret provider.

Example placeholders:

```powershell
dotnet user-secrets set "ConnectionStrings:ShECUms" "Host=localhost;Port=5432;Database=YOUR_DATABASE;Username=YOUR_ROLE;Password=YOUR_PASSWORD" --project src/UniCore.Api

dotnet user-secrets set "Jwt:SigningKey" "YOUR_SECURE_RANDOM_SIGNING_KEY" --project src/UniCore.Api
```

Replace all placeholders with appropriate local values.
Never commit real credentials or signing keys.

Existing development installations should preserve their
working database settings.

Database migrations must be reviewed before applying them
to an existing database.

## Running the Application

### Start the API

Open a terminal in the repository root:

```powershell
dotnet run --project src/UniCore.Api/UniCore.Api.csproj --urls http://127.0.0.1:5080
```

Keep the API terminal running.

### Start the Windows Client

Open a separate terminal in the repository root:

```powershell
dotnet build src/UniCore.App/UniCore.App.csproj -f net10.0-windows10.0.19041.0
```

Launch the generated Windows executable from its build output
directory or run the Windows target through Visual Studio.

The local client expects the API at:

```text
http://127.0.0.1:5080/
```

Use HTTPS for non-loopback deployments.

## API Overview

| Method | Endpoint | Purpose |
| --- | --- | --- |
| GET | /health | API health |
| GET | /health/database | Database health |
| POST | /api/auth/login | Authenticate user |
| POST | /api/auth/refresh | Refresh session |
| GET | /api/auth/me | Current user profile |
| POST | /api/auth/logout | Sign out |
| GET | /api/students/ | List students |
| GET | /api/students/{id} | Retrieve student |
| POST | /api/students/ | Create student |
| PUT | /api/students/{id} | Update student |
| DELETE | /api/students/{id} | Delete student |

Protected endpoints require appropriate authentication
and authorization.

## Automated Testing

Run domain tests:

```powershell
dotnet test tests/UniCore.Domain.Tests/UniCore.Domain.Tests.csproj
```

Run application tests:

```powershell
dotnet test tests/UniCore.Application.Tests/UniCore.Application.Tests.csproj
```

## Continuous Integration

GitHub Actions validates backend builds and automated tests.

The CI workflow builds the API and runs the domain and
application test projects independently of the MAUI workloads.

Windows desktop runtime validation is performed separately.

## Security Guidelines

- Never commit passwords, signing keys or access tokens.
- Keep local development configuration outside source control.
- Use least-privilege database accounts.
- Protect database backups from unauthorized access.
- Use HTTPS for remote deployments.
- Review dependency vulnerabilities regularly.
- Validate authorization on the server.
- Do not use development credentials in production.

## Technical Migration Notes

UniCore is the current product identity.

The original internal database name, database roles,
connection string key, and bootstrap environment variable
names are temporarily retained for compatibility.

Their migration is deferred until authorized PostgreSQL
administrator access is available.

Existing database records and migration history must be
preserved during that process.

The repository URL and local directory name may retain
their previous naming until the technical migration
is finalized.

## Project Information

- Product: UniCore
- Category: University Management System
- Client: .NET MAUI
- Backend: ASP.NET Core Web API
- Database: PostgreSQL
- Architecture: Clean Architecture / Modular Monolith
- Status: Academic software engineering project under development

---

UniCore aims to provide a maintainable foundation for
integrated academic and administrative management.
