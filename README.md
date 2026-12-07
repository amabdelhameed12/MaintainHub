# MaintainHub

> QR-based facility maintenance and work order management system — **.NET 8 + Angular 18 + SQL Server**, built with a DevOps-first mindset.

**Status:** In development (Phase 1 — application MVP)

Scan the QR code on any asset (AC unit, elevator, printer...) → report the problem → a work order is created, assigned to a technician, tracked in real time and closed with notes and history. Preventive maintenance schedules generate work orders automatically, and a dashboard shows open/overdue jobs and completion trends.

## Documentation

- [Requirements Analysis](docs/01-requirements-analysis.md)
- [Project Plan](docs/02-project-plan.md)
- [Database Design](docs/03-database-design.md)

## Architecture

Backend follows **Onion Architecture** with flat, independent projects (dependencies point inward only):

```
Backend/
  src/
    MaintainHub.Domain/         # Entities, enums, repository interfaces — no dependencies
    MaintainHub.Application/    # Services, DTOs, validators — depends on Domain only
    MaintainHub.Infrastructure/ # EF Core, identity, QR, SignalR, Hangfire — depends on Application + Domain
    MaintainHub.WebAPI/         # Controllers, composition root — depends on all three
  tests/
    MaintainHub.Domain.UnitTests/
    MaintainHub.Application.UnitTests/
    MaintainHub.WebAPI.IntegrationTests/
```

No MediatR/CQRS — plain Controller → Service → Repository flow, with a `Result<T>` pattern for expected failures instead of exceptions.

Frontend is Angular 18, standalone components (no NgModules), Signals for state, lazy-loaded feature routes.

## Tech Stack

**Backend:** ASP.NET Core Web API (.NET 8), Onion Architecture, EF Core 8 (Code-First), SQL Server, JWT auth + refresh tokens, BCrypt, SignalR, Hangfire, FluentValidation, Serilog, QRCoder
**Frontend:** Angular 18, PrimeNG 17, ngx-translate (Arabic / English + RTL), ng2-charts (Chart.js), html5-qrcode, @microsoft/signalr
**DevOps (roadmap):** GitHub Actions, Docker, Docker Compose, Nginx, Linux VPS, Kubernetes, Helm, ArgoCD, Prometheus, Grafana, Terraform

## Getting Started

### Prerequisites

- .NET 8 SDK
- Node.js 18+ and npm
- SQL Server (local or remote)

### Backend

```bash
cd Backend

# Set the real secrets (never committed) — run once per machine
dotnet user-secrets init --project src/MaintainHub.WebAPI
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=.;Database=MaintainHubDb;Trusted_Connection=True;TrustServerCertificate=True" --project src/MaintainHub.WebAPI
dotnet user-secrets set "Jwt:SigningKey" "<a long random secret, at least 32 characters>" --project src/MaintainHub.WebAPI

# Restore and build
dotnet restore
dotnet build

# Create the database schema (no migrations are committed yet — this is the first one)
dotnet ef migrations add InitialCreate -p src/MaintainHub.Infrastructure -s src/MaintainHub.WebAPI
dotnet ef database update -p src/MaintainHub.Infrastructure -s src/MaintainHub.WebAPI

# Run the API (also seeds demo roles/users/sites/assets on first run)
dotnet run --project src/MaintainHub.WebAPI
```

Swagger UI is available at `/swagger` when running in Development.

**Demo accounts** (seeded automatically, password `Passw0rd!` for all):
- `admin@maintainhub.demo` — Admin
- `supervisor@maintainhub.demo` — Supervisor
- `technician@maintainhub.demo` — Technician

### Frontend

```bash
cd Frontend/maintainhub-ui
npm install
npm start
```

The app runs at `http://localhost:4200` and expects the API at `http://localhost:5080/api` (see `src/environments/environment.development.ts`).

### Tests

```bash
cd Backend
dotnet test
```

## Roadmap

- [ ] Phase 1 — Application MVP (auth, assets, QR reporting, work orders, PM, dashboard)
- [ ] Phase 2 — Docker, Linux VPS deployment, CI/CD
- [ ] Phase 3 — Kubernetes, GitOps, observability

## Author

**Ahmed Mahmoud** — DevOps & Full Stack .NET Engineer
[LinkedIn](https://linkedin.com/in/ahmed-mahmoud-devops) · [GitHub](https://github.com/amabdelhameed12)
