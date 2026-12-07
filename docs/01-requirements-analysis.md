# 01 - Requirements Analysis

**Project:** MaintainHub - QR-based Facility Maintenance & Work Order Management
**Author:** Ahmed Mahmoud
**Status:** Draft v1 (Dec 2026)

---

## 1. Problem Statement

In most buildings (offices, schools, hospitals, malls) maintenance requests are still reported by phone calls, WhatsApp messages or paper forms. This causes:

- Lost or duplicated requests, with no single source of truth.
- No way to know **which exact asset** is broken (which AC unit? which floor?).
- No tracking of who is working on what, or how long repairs take.
- Preventive maintenance (filter changes, inspections) is forgotten until something fails.
- Management has no data on cost, downtime or technician workload.

## 2. Solution Overview

MaintainHub gives every physical asset (AC unit, elevator, printer, generator, pump...) a **unique QR code** stuck on it.

1. Anyone in the building **scans the QR code** with their phone camera.
2. A simple mobile page opens, already showing the asset name and location.
3. They describe the problem and optionally attach a photo -> a **Work Order** is created.
4. A **Supervisor** reviews it and assigns it to a **Technician**.
5. The technician updates progress from their phone and closes it with notes, photos and cost.
6. The supervisor verifies and closes the work order.
7. **Preventive maintenance** schedules generate work orders automatically.
8. A **dashboard** shows open orders, SLA breaches, cost and technician workload.

## 3. Users & Roles

| Role | Description | Main permissions |
|---|---|---|
| **Admin** | System owner | Manage users, sites, locations, categories, assets, settings; everything a Supervisor can do |
| **Supervisor** | Maintenance manager | View all work orders, assign / reassign, verify and close, manage PM schedules, view dashboard & reports |
| **Technician** | Field worker | View assigned work orders, start / hold / complete them, add comments, photos, labor hours and cost |
| **Requester** | Registered employee | Create work orders (via QR or form), track their own requests, add comments |
| **Guest** (no login) | Visitor / anyone | Scan a QR code and submit a report with name + phone only |

## 4. Scope

### 4.1 MVP (Phase 1 - this week)

- Authentication (JWT + refresh token) and role-based authorization.
- Sites and Locations management.
- Asset Categories and Assets management.
- QR code generation per asset (view, download PNG, print label sheet).
- Public QR scan page -> report a problem (guest or logged-in).
- Work Orders: create, assign, status workflow, comments, attachments (photos), status history.
- Priority-based SLA (due date calculated automatically).
- Real-time in-app notifications (SignalR).
- Preventive Maintenance schedules with automatic work order generation (Hangfire).
- Dashboard (KPIs + charts).
- Arabic / English UI with RTL support.
- Demo seed data and demo accounts.

### 4.2 Out of scope (later phases)

- Multi-tenancy (many organizations on one instance).
- Spare parts / inventory management.
- Email / SMS notifications.
- Mobile native app (the web app is responsive / PWA-ready instead).
- Vendor / contractor management.

## 5. Functional Requirements

### FR-1 Authentication & Users
- FR-1.1 Users log in with email + password and receive an access token (15 min) and refresh token (7 days).
- FR-1.2 Refresh token rotation; logout revokes the refresh token.
- FR-1.3 Admin can create, edit, deactivate users and set their role.
- FR-1.4 Passwords are hashed (never stored in plain text).

### FR-2 Sites & Locations
- FR-2.1 Admin manages Sites (building / branch) with name, code, address.
- FR-2.2 Admin manages Locations inside a site (floor, room / area).

### FR-3 Assets & QR Codes
- FR-3.1 Admin manages Asset Categories (e.g. HVAC, Electrical, Plumbing, IT, Elevators).
- FR-3.2 Admin manages Assets: code, name, category, location, manufacturer, model, serial number, purchase date, warranty expiry, status, photo.
- FR-3.3 Each asset gets a unique, non-guessable **QR token** (GUID). The QR encodes a URL: `https://<host>/r/<qrToken>`.
- FR-3.4 Admin can download a single QR (PNG) or print a label sheet for many assets.
- FR-3.5 Asset details page shows its full work order history.

### FR-4 Reporting via QR (public)
- FR-4.1 Scanning the QR opens a mobile-friendly page showing asset name, category and location.
- FR-4.2 A guest submits: problem description, optional photo, name, phone. A logged-in user only submits description and photo.
- FR-4.3 The page shows the asset's currently open work orders to avoid duplicate reports.
- FR-4.4 The public endpoint is rate-limited.
- FR-4.5 After submitting, the reporter receives the work order number (e.g. `WO-2026-00042`).

### FR-5 Work Orders
- FR-5.1 Fields: number, title, description, asset, type (Corrective / Preventive), priority, status, reporter, assigned technician, due date, started at, completed at, resolution notes, labor hours, cost.
- FR-5.2 Due date is calculated from priority SLA:

  | Priority | SLA |
  |---|---|
  | Critical | 4 hours |
  | High | 24 hours |
  | Medium | 3 days |
  | Low | 7 days |

- FR-5.3 Status workflow (see section 7). Invalid transitions are rejected by the domain model (`WorkOrder.ChangeStatus`).
- FR-5.4 Every status change is stored in a status history with user, time and note.
- FR-5.5 Users can add comments and attach photos (before / after).
- FR-5.6 Lists support filtering (status, priority, site, technician, date range), search, sorting and paging.
- FR-5.7 Overdue work orders are flagged.

### FR-6 Preventive Maintenance (PM)
- FR-6.1 Supervisor defines PM schedules per asset: title, instructions, frequency (daily / weekly / monthly / quarterly / yearly or every N days), default technician, start date.
- FR-6.2 A background job runs daily and creates Preventive work orders for schedules that are due, then moves `NextDueDate` forward.
- FR-6.3 Schedules can be paused / activated.

### FR-7 Notifications
- FR-7.1 Real-time notification when: a work order is assigned to me, a work order I reported changes status, a new work order is created (supervisors).
- FR-7.2 Notification bell with unread count; mark as read / mark all as read.

### FR-8 Dashboard & Reports
- FR-8.1 KPIs: open, in progress, overdue, completed this month, average resolution time (MTTR), total maintenance cost this month.
- FR-8.2 Charts: work orders by status, by priority, by category; trend over last 30 days; technician workload.
- FR-8.3 Export work orders list to Excel.

### FR-9 Audit
- FR-9.1 Create / update / delete operations record who did it and when (audit fields + audit log table).
- FR-9.2 Soft delete for master data.

## 6. Non-Functional Requirements

| Area | Requirement |
|---|---|
| Architecture | Onion Architecture: Domain / Application / Infrastructure / WebAPI, Backend and Frontend in separate folders |
| Security | JWT, role-based authorization, password hashing, rate limiting on public endpoints, input validation, no secrets in source control, HTTPS |
| Performance | Paged lists; indexes on common filters; API p95 < 300 ms for list endpoints on demo data |
| Usability | Mobile-first QR page; full Arabic (RTL) and English support |
| Reliability | Global exception handling with consistent error responses; health check endpoint |
| Observability | Structured logging (Serilog); health checks; metrics added in the DevOps phase |
| Testability | Unit tests for domain and application rules (status workflow, SLA); integration tests for main API endpoints |
| Portability | Runs on Windows (IIS) and Linux (Docker) with configuration only |
| Documentation | README with screenshots, architecture diagram, setup steps, demo accounts; Swagger for the API |

## 7. Work Order Status Workflow

```mermaid
stateDiagram-v2
    [*] --> Open : reported (QR / form / PM job)
    Open --> Assigned : supervisor assigns technician
    Open --> Cancelled : supervisor cancels
    Assigned --> InProgress : technician starts
    Assigned --> Open : unassigned
    InProgress --> OnHold : waiting (parts / access)
    OnHold --> InProgress : resumed
    InProgress --> Completed : technician completes (notes, hours, cost)
    Completed --> Closed : supervisor verifies
    Completed --> InProgress : supervisor rejects (rework)
    Closed --> [*]
    Cancelled --> [*]
```

| From | To | Who |
|---|---|---|
| Open | Assigned | Supervisor, Admin |
| Open | Cancelled | Supervisor, Admin |
| Assigned | InProgress | Assigned technician |
| Assigned | Open | Supervisor, Admin |
| InProgress | OnHold | Assigned technician |
| OnHold | InProgress | Assigned technician |
| InProgress | Completed | Assigned technician (resolution notes required) |
| Completed | Closed | Supervisor, Admin |
| Completed | InProgress | Supervisor, Admin (reason required) |

## 8. Main User Stories

1. *As a guest*, I scan the QR on a broken AC unit and report the problem with a photo in under 30 seconds, without creating an account.
2. *As a supervisor*, I get a real-time notification of the new request and assign it to the right technician.
3. *As a technician*, I see my assigned jobs on my phone, start one, and complete it with notes, hours and an "after" photo.
4. *As a supervisor*, I verify completed jobs and close them, or send them back for rework.
5. *As a supervisor*, I set a monthly filter-cleaning schedule for every AC unit and the system creates the work orders automatically.
6. *As an admin*, I add new assets and print a sheet of QR labels for them.
7. *As a manager*, I open the dashboard and see overdue jobs, average repair time and this month's cost.

## 9. Demo Accounts (seed)

| Role | Email | Password |
|---|---|---|
| Admin | admin@maintainhub.demo | Demo@12345 |
| Supervisor | supervisor@maintainhub.demo | Demo@12345 |
| Technician | tech1@maintainhub.demo | Demo@12345 |
| Technician | tech2@maintainhub.demo | Demo@12345 |
| Requester | user@maintainhub.demo | Demo@12345 |

> Demo passwords are for the public demo only and are seeded from configuration, not hard-coded for production.
