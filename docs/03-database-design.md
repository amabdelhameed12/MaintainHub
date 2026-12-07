# 03 - Database Design

**Database:** Microsoft SQL Server 2022 (EF Core Code-First migrations)
**Naming:** PascalCase tables (plural) and columns, `Id` as primary key, `<Entity>Id` as foreign key.

---

## 1. Entity Relationship Diagram

```mermaid
erDiagram
    Roles ||--o{ Users : has
    Users ||--o{ RefreshTokens : owns
    Sites ||--o{ Locations : contains
    Locations ||--o{ Assets : holds
    AssetCategories ||--o{ Assets : classifies
    Assets ||--o{ WorkOrders : "has"
    Assets ||--o{ PmSchedules : "has"
    PmSchedules ||--o{ WorkOrders : generates
    Users ||--o{ WorkOrders : "reports (optional)"
    Users ||--o{ WorkOrders : "assigned to"
    WorkOrders ||--o{ WorkOrderStatusHistory : tracks
    WorkOrders ||--o{ WorkOrderComments : has
    WorkOrders ||--o{ WorkOrderAttachments : has
    Users ||--o{ Notifications : receives
    Users ||--o{ AuditLogs : performs

    Roles {
        int Id PK
        nvarchar Name
    }
    Users {
        int Id PK
        nvarchar FullName
        nvarchar Email UK
        nvarchar PasswordHash
        int RoleId FK
        bit IsActive
    }
    Sites {
        int Id PK
        nvarchar Code UK
        nvarchar Name
    }
    Locations {
        int Id PK
        int SiteId FK
        nvarchar Name
        nvarchar Floor
    }
    AssetCategories {
        int Id PK
        nvarchar Name
    }
    Assets {
        int Id PK
        nvarchar Code UK
        uniqueidentifier QrToken UK
        int CategoryId FK
        int LocationId FK
        tinyint Status
    }
    WorkOrders {
        int Id PK
        nvarchar Number UK
        int AssetId FK
        tinyint Type
        tinyint Priority
        tinyint Status
        int AssignedToUserId FK
        datetime2 DueDate
    }
    PmSchedules {
        int Id PK
        int AssetId FK
        tinyint Frequency
        date NextDueDate
    }
    WorkOrderStatusHistory {
        int Id PK
        int WorkOrderId FK
        tinyint FromStatus
        tinyint ToStatus
    }
    WorkOrderComments {
        int Id PK
        int WorkOrderId FK
        int UserId FK
    }
    WorkOrderAttachments {
        int Id PK
        int WorkOrderId FK
        tinyint Kind
    }
    Notifications {
        int Id PK
        int UserId FK
        bit IsRead
    }
    AuditLogs {
        bigint Id PK
        nvarchar EntityName
        nvarchar Action
    }
    RefreshTokens {
        int Id PK
        int UserId FK
        nvarchar TokenHash UK
    }
```

## 2. Common Columns (BaseEntity)

Every business table (except `Roles`, `AuditLogs`, `RefreshTokens`, `Notifications`, `WorkOrderStatusHistory`) inherits these columns from `BaseEntity` in the **Domain** project:

| Column | Type | Notes |
|---|---|---|
| Id | int IDENTITY | Primary key |
| CreatedAt | datetime2 | UTC, set automatically in `SaveChanges` |
| CreatedBy | int NULL | User id, NULL for guest / system |
| UpdatedAt | datetime2 NULL | UTC |
| UpdatedBy | int NULL | |
| IsDeleted | bit | Soft delete, default 0, global query filter |

## 3. Tables

### 3.1 Roles
| Column | Type | Constraints |
|---|---|---|
| Id | int | PK (seeded: 1 Admin, 2 Supervisor, 3 Technician, 4 Requester) |
| Name | nvarchar(50) | NOT NULL, UNIQUE |

### 3.2 Users
| Column | Type | Constraints |
|---|---|---|
| FullName | nvarchar(150) | NOT NULL |
| Email | nvarchar(256) | NOT NULL, UNIQUE |
| PhoneNumber | nvarchar(30) | NULL |
| PasswordHash | nvarchar(500) | NOT NULL (ASP.NET Core `PasswordHasher`) |
| RoleId | int | FK -> Roles, NOT NULL |
| IsActive | bit | default 1 |
| PreferredLanguage | nvarchar(5) | default `'en'` (`en` / `ar`) |
| LastLoginAt | datetime2 | NULL |

### 3.3 RefreshTokens
| Column | Type | Constraints |
|---|---|---|
| Id | int | PK |
| UserId | int | FK -> Users, NOT NULL |
| TokenHash | nvarchar(200) | NOT NULL, UNIQUE (SHA-256 of the token, raw token never stored) |
| ExpiresAt | datetime2 | NOT NULL |
| CreatedAt | datetime2 | NOT NULL |
| RevokedAt | datetime2 | NULL |
| ReplacedByTokenHash | nvarchar(200) | NULL (rotation chain) |

### 3.4 Sites
| Column | Type | Constraints |
|---|---|---|
| Code | nvarchar(20) | NOT NULL, UNIQUE (e.g. `HQ`, `BR-01`) |
| Name | nvarchar(150) | NOT NULL |
| NameAr | nvarchar(150) | NULL |
| City | nvarchar(100) | NULL |
| Address | nvarchar(300) | NULL |

### 3.5 Locations
| Column | Type | Constraints |
|---|---|---|
| SiteId | int | FK -> Sites, NOT NULL |
| Name | nvarchar(150) | NOT NULL (e.g. `Server Room`, `Room 204`) |
| NameAr | nvarchar(150) | NULL |
| Floor | nvarchar(20) | NULL (e.g. `G`, `2`, `B1`) |
| | | UNIQUE (SiteId, Name) |

### 3.6 AssetCategories
| Column | Type | Constraints |
|---|---|---|
| Name | nvarchar(100) | NOT NULL, UNIQUE |
| NameAr | nvarchar(100) | NULL |
| Icon | nvarchar(50) | NULL (PrimeIcons name) |

### 3.7 Assets
| Column | Type | Constraints |
|---|---|---|
| Code | nvarchar(30) | NOT NULL, UNIQUE (e.g. `HVAC-0001`, generated) |
| QrToken | uniqueidentifier | NOT NULL, UNIQUE, default `NEWID()` |
| Name | nvarchar(150) | NOT NULL |
| NameAr | nvarchar(150) | NULL |
| CategoryId | int | FK -> AssetCategories, NOT NULL |
| LocationId | int | FK -> Locations, NOT NULL |
| Manufacturer | nvarchar(100) | NULL |
| Model | nvarchar(100) | NULL |
| SerialNumber | nvarchar(100) | NULL |
| PurchaseDate | date | NULL |
| WarrantyExpiryDate | date | NULL |
| PurchaseCost | decimal(18,2) | NULL |
| Status | tinyint | NOT NULL, enum `AssetStatus` (1 Operational, 2 UnderMaintenance, 3 OutOfService, 4 Retired) |
| ImagePath | nvarchar(300) | NULL |
| Notes | nvarchar(1000) | NULL |

### 3.8 WorkOrders
| Column | Type | Constraints |
|---|---|---|
| Number | nvarchar(20) | NOT NULL, UNIQUE (`WO-2026-00001`, generated from a SQL sequence) |
| Title | nvarchar(200) | NOT NULL |
| Description | nvarchar(2000) | NOT NULL |
| AssetId | int | FK -> Assets, NOT NULL |
| Type | tinyint | enum `WorkOrderType` (1 Corrective, 2 Preventive) |
| Priority | tinyint | enum `WorkOrderPriority` (1 Low, 2 Medium, 3 High, 4 Critical) |
| Status | tinyint | enum `WorkOrderStatus` (1 Open, 2 Assigned, 3 InProgress, 4 OnHold, 5 Completed, 6 Closed, 7 Cancelled) |
| Source | tinyint | enum `WorkOrderSource` (1 QrScan, 2 WebForm, 3 PmSchedule) |
| ReportedByUserId | int | FK -> Users, NULL (NULL = guest) |
| ReporterName | nvarchar(150) | NULL (guest only) |
| ReporterPhone | nvarchar(30) | NULL (guest only) |
| AssignedToUserId | int | FK -> Users, NULL |
| PmScheduleId | int | FK -> PmSchedules, NULL |
| DueDate | datetime2 | NOT NULL (CreatedAt + SLA) |
| AssignedAt | datetime2 | NULL |
| StartedAt | datetime2 | NULL |
| CompletedAt | datetime2 | NULL |
| ClosedAt | datetime2 | NULL |
| ResolutionNotes | nvarchar(2000) | NULL (required when Completed) |
| LaborHours | decimal(6,2) | NULL |
| Cost | decimal(18,2) | NULL |
| RowVersion | rowversion | Optimistic concurrency (two supervisors assigning at once) |

### 3.9 WorkOrderStatusHistory
| Column | Type | Constraints |
|---|---|---|
| Id | int | PK |
| WorkOrderId | int | FK -> WorkOrders, NOT NULL, CASCADE |
| FromStatus | tinyint | NULL (NULL on creation) |
| ToStatus | tinyint | NOT NULL |
| ChangedByUserId | int | FK -> Users, NULL (NULL = guest / system) |
| ChangedAt | datetime2 | NOT NULL |
| Note | nvarchar(500) | NULL |

### 3.10 WorkOrderComments
| Column | Type | Constraints |
|---|---|---|
| WorkOrderId | int | FK -> WorkOrders, NOT NULL, CASCADE |
| UserId | int | FK -> Users, NOT NULL |
| Body | nvarchar(2000) | NOT NULL |

### 3.11 WorkOrderAttachments
| Column | Type | Constraints |
|---|---|---|
| WorkOrderId | int | FK -> WorkOrders, NOT NULL, CASCADE |
| Kind | tinyint | enum `AttachmentKind` (1 Before, 2 After, 3 Other) |
| FileName | nvarchar(260) | NOT NULL (original name) |
| StoragePath | nvarchar(400) | NOT NULL (generated name, never the user's name) |
| ContentType | nvarchar(100) | NOT NULL (only image/jpeg, image/png, image/webp) |
| SizeBytes | int | NOT NULL (max 5 MB) |

### 3.12 PmSchedules
| Column | Type | Constraints |
|---|---|---|
| AssetId | int | FK -> Assets, NOT NULL |
| Title | nvarchar(200) | NOT NULL |
| Instructions | nvarchar(2000) | NULL (checklist text) |
| Frequency | tinyint | enum `PmFrequency` (1 Daily, 2 Weekly, 3 Monthly, 4 Quarterly, 5 Yearly, 6 CustomDays) |
| IntervalDays | int | NULL (only for CustomDays) |
| Priority | tinyint | default Medium |
| DefaultAssigneeId | int | FK -> Users, NULL |
| StartDate | date | NOT NULL |
| NextDueDate | date | NOT NULL |
| LastGeneratedAt | datetime2 | NULL |
| IsActive | bit | default 1 |

### 3.13 Notifications
| Column | Type | Constraints |
|---|---|---|
| Id | int | PK |
| UserId | int | FK -> Users, NOT NULL |
| Type | tinyint | enum `NotificationType` (1 WorkOrderCreated, 2 WorkOrderAssigned, 3 StatusChanged, 4 CommentAdded, 5 Overdue) |
| Title | nvarchar(200) | NOT NULL |
| Message | nvarchar(500) | NOT NULL |
| Link | nvarchar(300) | NULL (e.g. `/work-orders/42`) |
| IsRead | bit | default 0 |
| CreatedAt | datetime2 | NOT NULL |

### 3.14 AuditLogs
| Column | Type | Constraints |
|---|---|---|
| Id | bigint | PK |
| UserId | int | NULL |
| EntityName | nvarchar(100) | NOT NULL |
| EntityId | nvarchar(50) | NOT NULL |
| Action | nvarchar(20) | NOT NULL (`Created` / `Updated` / `Deleted`) |
| Changes | nvarchar(max) | NULL (JSON: old / new values of changed columns) |
| CreatedAt | datetime2 | NOT NULL |

## 4. Indexes

| Table | Index | Reason |
|---|---|---|
| Users | UX_Users_Email | Login lookup |
| Assets | UX_Assets_QrToken | QR scan lookup (public page, hot path) |
| Assets | UX_Assets_Code | Search by code |
| Assets | IX_Assets_LocationId, IX_Assets_CategoryId | Filters |
| WorkOrders | UX_WorkOrders_Number | Lookup by number |
| WorkOrders | IX_WorkOrders_Status_Priority (INCLUDE DueDate) | Main list + dashboard |
| WorkOrders | IX_WorkOrders_AssignedToUserId_Status | "My jobs" for technicians |
| WorkOrders | IX_WorkOrders_AssetId | Asset history |
| WorkOrders | IX_WorkOrders_CreatedAt | Date range filters, trend chart |
| PmSchedules | IX_PmSchedules_IsActive_NextDueDate | Daily PM job |
| Notifications | IX_Notifications_UserId_IsRead | Bell unread count |
| RefreshTokens | UX_RefreshTokens_TokenHash | Refresh lookup |

## 5. Enums (Domain project)

```csharp
public enum AssetStatus       : byte { Operational = 1, UnderMaintenance, OutOfService, Retired }
public enum WorkOrderType     : byte { Corrective = 1, Preventive }
public enum WorkOrderPriority : byte { Low = 1, Medium, High, Critical }
public enum WorkOrderStatus   : byte { Open = 1, Assigned, InProgress, OnHold, Completed, Closed, Cancelled }
public enum WorkOrderSource   : byte { QrScan = 1, WebForm, PmSchedule }
public enum AttachmentKind    : byte { Before = 1, After, Other }
public enum PmFrequency       : byte { Daily = 1, Weekly, Monthly, Quarterly, Yearly, CustomDays }
public enum NotificationType  : byte { WorkOrderCreated = 1, WorkOrderAssigned, StatusChanged, CommentAdded, Overdue }
```

## 6. Delete Behavior

- Master data (Sites, Locations, Categories, Assets, Users) -> **soft delete** only; `Restrict` on FKs so history is never lost.
- Work order children (history, comments, attachments) -> `Cascade` from WorkOrders (work orders themselves are soft-deleted).
- Users are deactivated (`IsActive = 0`) rather than deleted.

## 7. Seed Data (Development / Demo)

- 4 roles, 5 demo users (see requirements doc).
- 2 sites: `HQ - Head Office (Riyadh)`, `BR-01 - Branch (Jeddah)`.
- ~12 locations (floors, server room, lobby, kitchen, parking).
- 6 categories: HVAC, Electrical, Plumbing, IT Equipment, Elevators, Fire Safety.
- ~30 assets spread across locations.
- ~60 work orders over the last 60 days in all statuses (so the dashboard has real-looking charts).
- 8 PM schedules (monthly AC filter cleaning, quarterly generator check, yearly fire extinguisher inspection...).
