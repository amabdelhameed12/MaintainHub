# MaintainHub

> QR-based facility maintenance and work order management system — **.NET 8 + Angular 18 + SQL Server**, built with a DevOps-first mindset.

[![Deploy](https://github.com/amabdelhameed12/MaintainHub/actions/workflows/deploy.yml/badge.svg)](https://github.com/amabdelhameed12/MaintainHub/actions/workflows/deploy.yml)
[![Backend CI](https://github.com/amabdelhameed12/MaintainHub/actions/workflows/backend-ci.yml/badge.svg)](https://github.com/amabdelhameed12/MaintainHub/actions/workflows/backend-ci.yml)
[![Frontend CI](https://github.com/amabdelhameed12/MaintainHub/actions/workflows/frontend-ci.yml/badge.svg)](https://github.com/amabdelhameed12/MaintainHub/actions/workflows/frontend-ci.yml)

**Live demo:** https://maintainhub.runasp.net — sign in with one of the [demo accounts](#demo-accounts) (API docs at [/swagger](https://maintainhub.runasp.net/swagger))

**Status:** Phase 1 (application MVP) done and deployed — Phase 2 (Docker, Linux VPS) in progress

Scan the QR code on any asset (AC unit, elevator, printer...) → report the problem → a work order is created, assigned to a technician, tracked in real time and closed with notes and history. Preventive maintenance schedules generate work orders automatically, and a dashboard shows open/overdue jobs and completion trends.

## Screenshots

![Dashboard](docs/screenshots/dashboard.jpg)

| Work orders | Work order details |
| --- | --- |
| ![Work orders](docs/screenshots/work-orders.jpg) | ![Work order details](docs/screenshots/work-order-detail.jpg) |

| Sign in | Public QR fault report (no login) |
| --- | --- |
| ![Sign in](docs/screenshots/login.jpg) | ![QR fault report](docs/screenshots/qr-report.jpg) |

The UI is bilingual (Arabic RTL by default, English LTR) with a visual identity inspired by Najdi architecture: palm green, sand and desert gold.

## Demo accounts

The database is seeded on first run with three facilities in Ha'il, 27 assets and six months of work order history. All demo accounts use the password `Passw0rd!`:

| Role | Email |
| --- | --- |
| Administrator | `admin@maintainhub.demo` |
| Maintenance supervisor | `supervisor@maintainhub.demo` |
| Technician | `technician@maintainhub.demo` |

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

## Deployment

Every push to `main` that touches the app runs the [Deploy workflow](.github/workflows/deploy.yml):

1. Builds the Angular app for production
2. Publishes the .NET 8 API and copies the Angular build into its `wwwroot`, so one site serves both
3. Injects the production connection string from GitHub Secrets into `web.config`
4. Deploys to MonsterASP.NET (Windows / IIS) with Web Deploy, taking the app offline only for the file swap
5. Runs a quick check against the live site

Migrations and demo data are applied by the API on startup.

## Getting Started

### Prerequisites

- .NET 8 SDK
- Node.js 18+ and npm
- SQL Server (local or remote)

### Quick start (Windows)

```bash
setup.bat     # one time only: restores packages, creates the DB, installs npm packages
run-dev.bat   # every time after: opens Backend and Frontend each in their own window
```

Backend: http://localhost:5080/swagger — Frontend: http://localhost:4200

### Backend (manual steps)

```bash
cd Backend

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
cd Frontend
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

- [x] Phase 1 — Application MVP (auth, assets, QR reporting, work orders, PM, dashboard)
- [x] CI (build + tests) and CD to MonsterASP.NET with GitHub Actions
- [ ] Phase 2 — Docker, Linux VPS deployment, CI/CD
- [ ] Phase 3 — Kubernetes, GitOps, observability

## Author

**Ahmed Mahmoud** — DevOps & Full Stack .NET Engineer
[LinkedIn](https://linkedin.com/in/ahmed-mahmoud-devops) · [GitHub](https://github.com/amabdelhameed12)
