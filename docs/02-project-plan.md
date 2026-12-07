# 02 - Project Plan

**Project:** MaintainHub - QR-based Facility Maintenance & Work Order Management
**Start:** Mon, Dec 7, 2026 - **Application MVP target:** Fri, Dec 11, 2026

---

## 1. Tech Stack

| Layer | Technology |
|---|---|
| Backend | .NET 10 (LTS), ASP.NET Core Web API, EF Core 10, Onion Architecture |
| Database | SQL Server 2022 |
| Auth | JWT access token + rotating refresh token, role-based policies |
| Validation | FluentValidation |
| Real-time | SignalR |
| Background jobs | Hangfire (SQL Server storage) |
| QR codes | QRCoder |
| Excel export | ClosedXML |
| Logging | Serilog (console + file) |
| API docs | Swagger UI / OpenAPI |
| Tests | xUnit, FluentAssertions, Moq, WebApplicationFactory (+ Testcontainers SQL Server in the DevOps phase) |
| Frontend | Angular (latest stable), standalone components, Signals, PrimeNG, ngx-translate (AR / EN + RTL), Chart.js, html5-qrcode (in-app scanner) |
| CI/CD | GitHub Actions |
| Hosting (Phase 1) | MonsterASP.NET (Windows / IIS, free) |
| Hosting (Phase 2+) | Ubuntu Linux VPS, Docker Compose, Nginx, Let's Encrypt |
| Phase 3 | Kubernetes, Helm, ArgoCD, Prometheus, Grafana, OpenTelemetry, Terraform |

## 2. Solution Structure

```
MaintainHub/
├── Backend/
│   ├── MaintainHub.sln
│   ├── src/
│   │   ├── MaintainHub.Domain/          # Core: entities, enums, domain rules (status transitions, SLA), repository interfaces (IRepository<T>, IWorkOrderRepository, IUnitOfWork). No dependencies.
│   │   ├── MaintainHub.Application/     # Services (business use cases), DTOs, validators, mapping, service interfaces (IQrCodeService, IFileStorage, INotificationService, ICurrentUser)
│   │   ├── MaintainHub.Infrastructure/  # EF Core DbContext, repositories + Unit of Work, configurations, migrations, seed, JWT, QR (QRCoder), Hangfire jobs, file storage, Excel export
│   │   └── MaintainHub.WebAPI/          # Controllers, SignalR hubs, middleware, DI composition root, Program.cs, appsettings
│   └── tests/
│       ├── MaintainHub.Domain.UnitTests/
│       ├── MaintainHub.Application.UnitTests/
│       └── MaintainHub.WebAPI.IntegrationTests/
├── Frontend/
│   └── maintainhub-ui/              # Angular app
│       └── src/app/
│           ├── core/            # auth, interceptors, guards, services, signalr
│           ├── shared/          # shared components, pipes
│           ├── layout/          # shell, sidebar, topbar, notification bell
│           └── features/        # dashboard, assets, sites, work-orders, pm-schedules, users, public-report
├── docs/                        # requirements, plan, database design, architecture, screenshots
├── .github/workflows/           # CI pipelines
├── .gitignore
├── .editorconfig
└── README.md
```

**Architecture: Onion (Clean) Architecture.** Dependencies always point inward:

```mermaid
flowchart LR
    API[WebAPI] --> APP[Application]
    API --> INF[Infrastructure]
    INF --> APP
    APP --> DOM[Domain]
```

- **Domain** knows nothing about EF Core, HTTP or any library.
- Request flow: **Controller -> Service (Application) -> Repository interface (Domain) -> Repository implementation (Infrastructure) -> SQL Server**.
- Interfaces live in the inner layers; **Infrastructure** implements them (dependency inversion), so services never depend on EF Core.
- **WebAPI** is the composition root that wires everything with dependency injection.
- Rich domain model: business rules live in entities (e.g. `workOrder.Assign(...)`, `workOrder.ChangeStatus(...)`), not in controllers.
- Deliberately **no** MediatR / full CQRS - plain application services keep the code simple and readable for a project this size.

## 3. API Overview (v1)

| Area | Endpoints |
|---|---|
| Auth | `POST /api/auth/login`, `POST /api/auth/refresh`, `POST /api/auth/logout`, `GET /api/auth/me` |
| Users | `GET/POST /api/users`, `PUT /api/users/{id}`, `PATCH /api/users/{id}/status` |
| Sites | CRUD `/api/sites` |
| Locations | CRUD `/api/locations` (filter by site) |
| Categories | CRUD `/api/asset-categories` |
| Assets | CRUD `/api/assets`, `GET /api/assets/{id}/qr` (PNG), `POST /api/assets/qr-labels` (printable sheet), `GET /api/assets/{id}/work-orders` |
| Public | `GET /api/public/assets/{qrToken}`, `POST /api/public/assets/{qrToken}/reports` (rate-limited, anonymous) |
| Work orders | `GET /api/work-orders` (filter, sort, page), `GET /api/work-orders/{id}`, `POST /api/work-orders`, `POST /api/work-orders/{id}/assign`, `POST /api/work-orders/{id}/status`, `POST/GET /api/work-orders/{id}/comments`, `POST /api/work-orders/{id}/attachments`, `GET /api/work-orders/export` |
| PM schedules | CRUD `/api/pm-schedules`, `PATCH /api/pm-schedules/{id}/toggle` |
| Notifications | `GET /api/notifications`, `PATCH /api/notifications/{id}/read`, `PATCH /api/notifications/read-all` |
| Dashboard | `GET /api/dashboard/summary`, `GET /api/dashboard/charts` |
| Health | `GET /health` |
| SignalR | `/hubs/notifications` |

All responses use one envelope for errors (ProblemDetails) and one paging format: `{ items, page, pageSize, totalCount }`.

## 4. Daily Plan (Phase 1 - Application)

| Day | Goal | Deliverables | Branch(es) |
|---|---|---|---|
| **Mon Dec 7** | Analysis & design | Requirements, plan, DB design (these docs), project name, folder | `main` (docs) |
| **Tue Dec 8** | Foundations + Auth | Solution & projects, EF Core entities + configurations + first migration + seed, global error handling, Serilog, Swagger, JWT login / refresh / logout, role policies; Angular app shell, routing, login page, auth interceptor & guards | `feature/backend-foundation`, `feature/auth`, `feature/frontend-shell` |
| **Wed Dec 9** | Master data + QR | Sites, Locations, Categories, Assets (API + Angular screens), QR generation & download, label sheet, public QR report page | `feature/assets`, `feature/qr-reporting` |
| **Thu Dec 10** | Work orders core | Work order list (filters / paging), details page, assign, status workflow with rules, history timeline, comments, photo attachments, SLA due dates, SignalR notifications + bell | `feature/work-orders`, `feature/notifications` |
| **Fri Dec 11** | PM, dashboard, polish, ship | Hangfire PM job, PM screens, dashboard KPIs + charts, Excel export, Arabic/RTL, unit + integration tests, GitHub Actions CI (build + test), README with screenshots, deploy demo to MonsterASP | `feature/pm-dashboard`, `feature/i18n`, `chore/ci`, `docs/readme` |

**Buffer rule:** if a day slips, Arabic/RTL and Excel export move to next week first; the core flow (QR -> work order -> assign -> complete -> dashboard) is never cut.

## 5. Next Phases

### Phase 2 - Linux & Containers (week of Dec 14)
- Multi-stage Dockerfiles (API + Angular served by Nginx).
- `docker-compose.yml`: api, ui, sqlserver, (seq for logs) - one command to run everything locally.
- Ubuntu VM locally first, then a Linux VPS: Docker, Nginx reverse proxy, Let's Encrypt SSL, firewall (ufw), non-root user, automatic security updates.
- GitHub Actions CD: build images -> push to GitHub Container Registry -> deploy to VPS over SSH.
- Database backups (scheduled `BACKUP DATABASE` to a mounted volume).

### Phase 3 - Kubernetes & Observability
- Kubernetes manifests -> Helm chart; ConfigMaps, Secrets, liveness / readiness probes, resource limits.
- GitOps with ArgoCD.
- OpenTelemetry metrics + Prometheus + Grafana dashboard (requests, latency, errors, open work orders).
- Terraform for cloud infrastructure in `infra/` (documented, not left running to avoid cost).

### Phase 4 - Product extras (optional)
- Multi-tenancy, spare parts inventory, email notifications, PWA install.

## 6. Engineering Practices

**Git & GitHub**
- `main` is always deployable; work happens on short-lived `feature/*` branches merged through Pull Requests (squash merge).
- Conventional Commits: `feat:`, `fix:`, `refactor:`, `test:`, `docs:`, `chore:`, `ci:`.
- Small, focused commits pushed every working day; commits under the author's own name and real dates.
- GitHub Issues for each feature + a Project board (To do / In progress / Done); PRs reference issues (`Closes #12`).
- Protect `main`: CI must pass before merge.

**Code**
- Thin controllers; business rules in Domain entities and Application services; data access only in Infrastructure.
- DTOs live in Application - entities are never returned from the API.
- Async all the way, `CancellationToken` passed through.
- Validation with FluentValidation; consistent ProblemDetails errors.
- No magic strings: roles, policies and claims as constants.
- `.editorconfig` + `dotnet format`; Angular ESLint + Prettier.

**Security**
- Secrets in `dotnet user-secrets` locally and environment variables / GitHub Secrets in CI; only `appsettings.example.json` committed.
- Rate limiting on public and auth endpoints; upload type & size checks; files stored with generated names outside `wwwroot`.
- CORS restricted to the frontend origin.

**Definition of Done (per feature)**
1. API endpoint + Swagger docs.
2. Angular screen wired to it, works in AR and EN.
3. Business rules covered by unit tests.
4. No warnings in build; CI green.
5. Merged to `main` through a PR.

## 7. Risks

| Risk | Mitigation |
|---|---|
| 5 days alongside a full-time job | Fixed MVP scope + buffer rule (section 4) |
| Free hosting limits (no custom domain, resource caps) | Linux VPS in Phase 2 |
| SQL Server on Linux needs >= 2 GB RAM | Choose a VPS with 4 GB RAM |
| QR camera access needs HTTPS | Demo is served over HTTPS; local testing via `ng serve --ssl` |
