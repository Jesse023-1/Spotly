# Spotly

**Book campus rooms, labs and equipment without double bookings.**

Spotly is a campus resource booking system built as the final project for **420-U54-LA** (Team G2). Members search for a study room, lab or piece of equipment, book a time slot and manage their bookings. Admins manage the resources, approve or reject requests and see everything on a calendar. It runs on Microsoft Azure.

**Live app:** https://spotly-app-g2.azurewebsites.net
**Live API:** https://spotly-api-g2.azurewebsites.net

## Features

**Members**

- Search resources by name or code, filter by category (Room, Lab, Equipment) and by "free on this date"
- Book a time slot. A slot that overlaps an existing booking on the same resource is refused, even when two people submit at the same moment
- **My bookings**: see your own bookings and their status (Pending, Approved, Rejected, Cancelled)
- Cancel a booking up to **24 hours** before it starts. The Cancel button disappears after that
- Calendar with a week view and a month view, showing only your own bookings

**Admins**

- Add, edit and delete resources (a resource that already has bookings can't be deleted, but it can be marked inactive)
- Approve or reject booking requests
- Calendar of every booking, filterable by resource and category

**Security**

- Two roles: `Member` and `Admin`
- The website signs users in with a cookie. The API issues a **JWT** that the website sends with every API call
- Browsing resources and getting a token are public. Every other API endpoint requires a valid token, and `/api/admin/*` requires the Admin role

## Architecture

![Spotly architecture](docs/architecture.png)

| Project         | What it does                                                                   |
| --------------- | ------------------------------------------------------------------------------ |
| `Spotly.Web`    | ASP.NET Core MVC website. Talks only to the API, never to the database         |
| `Spotly.Api`    | ASP.NET Core Web API. Identity, JWT, booking rules, EF Core and migrations     |
| `Spotly.Shared` | Models and rules shared by both (`Booking`, `Resource`, `BookingRules`, roles) |
| `Spotly.Tests`  | xUnit tests, run against an in-memory SQLite database                          |

**Where the double-booking check lives:** `Spotly.Api/Services/BookingService.cs`. It checks for an overlapping booking inside a `Serializable` transaction, so SQL Server locks the time range while it checks and two simultaneous requests can't both succeed.

### Azure resources

| What                                 | Azure service                  | Name                           |
| ------------------------------------ | ------------------------------ | ------------------------------ |
| Website                              | App Service (Linux, container) | `spotly-app-g2`                |
| API                                  | App Service (Linux, container) | `spotly-api-g2`                |
| Database                             | Azure SQL Database             | `spotly-db` on `spotly-sql-g2` |
| Secrets (connection string, JWT key) | Key Vault                      | `spotly-secrets-g2`            |
| Monitoring                           | Application Insights           | `spotly-status`                |
| Docker images                        | Container Registry             | `spotlyacrg2`                  |

No secret is stored in the code or in App Service. Each App Service has a managed identity, and its settings are Key Vault references such as `@Microsoft.KeyVault(VaultName=spotly-secrets-g2;SecretName=BookingDB)`.

## Tech stack

.NET 10 · ASP.NET Core MVC and Web API · Entity Framework Core (SQL Server) · ASP.NET Core Identity · JWT bearer auth · Bootstrap · xUnit · Docker · Azure App Service, Azure SQL, Key Vault, Application Insights, Container Registry

## Run it locally

### Option 1: Docker (easiest)

Requires Docker Desktop.

```bash
git clone https://github.com/Jesse023-1/Spotly.git
cd Spotly
docker compose up --build
```

| Service    | URL                   |
| ---------- | --------------------- |
| Website    | http://localhost:8080 |
| API        | http://localhost:8081 |
| SQL Server | localhost,1433        |

The API applies the EF Core migrations and seeds the data when it starts, so there is no database step. On the very first start SQL Server can take a few seconds to be ready, and the API restarts by itself until it is.

### Option 2: Visual Studio

Requires the .NET 10 SDK and SQL Server LocalDB (installed with Visual Studio).

1. Open `Spotly.slnx`.
2. Pick the **API + Website** launch profile (from `Spotly.slnLaunch`) and press F5. It starts the API on https://localhost:7184 and the website next to it.

Or from a terminal, in two windows:

```bash
dotnet run --project Spotly.Api --launch-profile https
dotnet run --project Spotly.Web --launch-profile https
```

### Settings

| Setting                                 | Used by | Local value                                                 | On Azure                                                                         |
| --------------------------------------- | ------- | ----------------------------------------------------------- | -------------------------------------------------------------------------------- |
| `ConnectionStrings__BookingDB`          | API     | LocalDB, or the `db` container in Docker                    | Key Vault reference                                                              |
| `Jwt__Key`                              | API     | Optional in Development: a random key is generated at start | Key Vault reference, at least 32 characters. The API refuses to start without it |
| `SeedUsers__Password`                   | API     | Set in `Spotly.Api/appsettings.Development.json`            | Key Vault reference                                                              |
| `ApiBaseUrl`                            | Website | `https://localhost:7184`, or `http://api:8080/` in Docker   | `https://spotly-api-g2.azurewebsites.net`                                        |
| `APPLICATIONINSIGHTS_CONNECTION_STRING` | Both    | Not set, so telemetry is off                                | App setting                                                                      |

### Database migrations

Migrations live in `Spotly.Api/Migrations` and run automatically at startup. To add one after changing a model:

```bash
dotnet tool install --global dotnet-ef   # once
dotnet ef migrations add <Name> --project Spotly.Api
```

## Demo accounts

When `SeedUsers__Password` is set, the API creates these accounts on start. They all share that password.

| Email                  | Roles         |
| ---------------------- | ------------- |
| `admin@spotly.local`   | Admin, Member |
| `member1@spotly.local` | Member        |
| `member2@spotly.local` | Member        |
| `member3@spotly.local` | Member        |

The database is also seeded with 22 campus resources (rooms, labs and equipment).

## API endpoints

| Method                 | Route                                                                 | Who                                |
| ---------------------- | --------------------------------------------------------------------- | ---------------------------------- |
| POST                   | `/api/auth/token`                                                     | Anyone (returns a JWT)             |
| POST                   | `/api/auth/register`                                                  | Anyone                             |
| GET                    | `/api/auth/me`                                                        | Member or Admin                    |
| GET                    | `/api/resources`, `/api/resources/{id}`                               | Anyone                             |
| POST                   | `/api/bookings`                                                       | Member or Admin                    |
| GET                    | `/api/bookings/mine`, `/api/bookings/calendar`, `/api/bookings/{id}`  | Member or Admin                    |
| DELETE                 | `/api/bookings/{id}`                                                  | Member or Admin (cancel, 24h rule) |
| GET, POST, PUT, DELETE | `/api/admin/resources`                                                | Admin                              |
| GET                    | `/api/admin/bookings`, `/api/admin/calendar`                          | Admin                              |
| POST                   | `/api/admin/bookings/{id}/approve`, `/api/admin/bookings/{id}/reject` | Admin                              |

`Spotly.Api/Spotly.Api.http` has ready-made requests you can send from Visual Studio.

## Tests

```bash
dotnet test
```

72 tests in `Spotly.Tests` cover overlap and double-booking detection (including two bookings submitted at the same time), the 24-hour cancel rule, the booking service, resource search and filters, the calendar, and JWT creation.

## Team G2

| Member              | Role            | Main work                                                                                |
| ------------------- | --------------- | ---------------------------------------------------------------------------------------- |
| Ilian Adeleke       | DevOps & Docs   | Azure deployment, Docker and compose, Web/API split, My bookings and the 24h cancel rule |
| Jacky Bolap         | Frontend & Docs | UI and theme, login and roles with JWT, calendar, web to API calls, tests                |
| Cauê Argueiro Leite | Backend & Docs  | Resource search and filters, tests                                                       |
| Jesse John Dizon    | Backend & Docs  | Project setup, models, booking service and API controllers                               |

## AI disclosure

We used Claude to explain DevOps and Azure steps, review the project for missing error handling, and help with the architecture diagram. We used ChatGPT to check which Azure services are available on a student subscription, and Gemini for seed data ideas.
