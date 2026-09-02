# Hospital Case Study: System Design and Business Architecture

> Source of truth: repository `master` at `a7a4e242910c2ffbc10350b8662f3fe64da5485b`, reviewed 2 September 2026. This document describes implemented behavior. “Future” statements are proposals, not current capabilities.

## 1. System overview

Hospital One is a multi-client hospital-management case study. It demonstrates administration, patient-facing access, clinical and financial workflow APIs, shared identity, PostgreSQL persistence, and automated validation. It is not a production electronic-health-record system.

| Component | Purpose and users |
|---|---|
| Hospital API | Central REST boundary and business rules for all authenticated clients |
| Hospital Identity | ASP.NET Core Identity/OpenIddict issuer; login, users, roles, claims |
| BFF | OIDC session and token broker for the two browser applications |
| Admin React portal | Administrators; dashboards, identity, files, and broad resource CRUD |
| Patient React portal | Patient role; dashboard, booking form, read-only health resources, files, profile |
| Windows desktop | WPF administration client; dashboard and metadata-driven resource CRUD |
| PostgreSQL | Separate hospital and identity databases; EF Core migrations and hospital procedures |
| GitHub Actions | Backend, Admin, Patient, and Windows validation around `master` |

```mermaid
flowchart TB
  Admin[Administrator / billing / clinical staff]
  Patient[Patient]
  DesktopUser[Windows administrator]
  Admin --> AdminUI[Admin React portal]
  Patient --> PatientUI[Patient React portal]
  DesktopUser --> WPF[WPF desktop]
  AdminUI --> BFF[Hospital BFF]
  PatientUI --> BFF
  BFF --> Identity[Hospital Identity / OpenIddict]
  BFF --> API[Hospital REST API]
  WPF --> API
  API --> Identity
  API --> HospitalDB[(Hospital PostgreSQL)]
  Identity --> IdentityDB[(Identity PostgreSQL)]
```

## 2. System architecture

```mermaid
flowchart TB
  subgraph Presentation
    AR[Admin React] ~~~ PR[Patient React] ~~~ WD[WPF Desktop]
    API[ASP.NET Core API] ~~~ ID[Identity] ~~~ BFF[BFF]
  end
  subgraph Application
    CQRS[Commands, queries, DTOs]
    MED[MediatR behaviors and handlers]
    PORTS[Repository and Unit of Work interfaces]
  end
  subgraph Domain
    ENT[Entities, enums, domain exceptions]
  end
  subgraph Infrastructure
    EF[EF Core repositories and Unit of Work]
    SP[PostgreSQL procedure adapter]
    PG[(PostgreSQL)]
  end
  API --> CQRS --> MED --> PORTS
  MED --> ENT
  EF --> PORTS
  EF --> ENT
  EF --> PG
  SP --> PG
  AR --> BFF --> API
  PR --> BFF
  WD --> API
  ID --> PG
```

`Hospital.Domain` has no infrastructure dependency. `Hospital.Application` depends on Domain and declares ports. `Hospital.Infrastructure` implements those ports using EF Core/Npgsql. `Hospital.Api` composes the graph. Dependency inversion therefore lets application handlers depend on abstractions while concrete persistence points inward. Identity and BFF are separate hosts, not Clean Architecture layers.

## 3. Backend design

- ASP.NET Core exposes versioned controller workflows and metadata-generated minimal CRUD routes under `/api/v1`.
- MediatR separates commands/queries from HTTP. FluentValidation, logging, and slow-request (>500 ms) behaviors form the application pipeline.
- `IRepository<TEntity,TKey>` supplies get/list/query/find/add/update/remove. Specialized patient and appointment repositories implement search, MRN lookup, and schedule-conflict checks. `IUnitOfWork` controls EF saves and exposes transactions.
- `HospitalDbContext` uses Npgsql/EF Core. A hosted initializer applies migrations and seed/reference data at startup. Design-time configuration comes from user secrets/environment variables.
- `ApiExceptionHandler` maps not-found 404, conflict 409, validation/domain-rule 422, forbidden 403, and unexpected failures 500 to Problem Details.
- Correlation, request timing, and security-header middleware run before authentication/authorization. Swagger/OAuth, CORS, and the development-token bridge exist only in Development; health endpoints remain mapped.

```mermaid
sequenceDiagram
  participant C as Client
  participant A as API endpoint
  participant M as MediatR pipeline
  participant H as Handler
  participant R as Repository
  participant U as UnitOfWork
  participant P as PostgreSQL
  C->>A: HTTP request + credentials
  A->>M: Command or query
  M->>M: Validate, log, time
  M->>H: Handle
  H->>R: Read or change aggregate
  R->>P: Parameterized EF query
  H->>U: SaveChanges (write)
  U->>P: Commit
  H-->>A: DTO/entity
  A-->>C: 2xx or Problem Details
```

## 4. Frontend design

Both Vite/React/TypeScript applications consume `frontend/shared`: MUI theme/components, Zustand session/UI state, TanStack Query, React Router guards, Axios clients, resource metadata, Zod/react-hook-form patterns, and notifications.

The Admin routes are login, dashboard, `resources/:route`, identity users/roles, files, and status pages. Its catalog spans hospital operations; generic `ResourcePage` provides paging, forms, tables/dialogs, and CRUD. Dashboard counts come from the backend, but trend chart arrays are sample UI data.

The Patient routes are dashboard, appointment booking, read-only `health/:route`, files, profile, and status pages. The booking form currently asks for raw patient/doctor UUIDs and submits a real appointment command. Dashboard summary cards are currently static examples. Although the route guard requires `User` or `Patient`, repository APIs do not consistently constrain records to the signed-in patient; this is a known privacy gap.

Axios adds correlation IDs and CSRF headers on unsafe calls, performs one shared refresh attempt after 401, redirects on 403, and normalizes errors. Browser code holds the BFF cookie implicitly and profile state in memory; it does not store access tokens in local/session storage.

## 5. Windows desktop design

The desktop is **WPF on .NET 8**, using MVVM-style view models, host-based dependency injection, `HttpClientFactory`, and XAML views. `LoginWindow` opens first; `MainWindow` supplies a dashboard, grouped navigation, metadata-driven resource grids, editors, paging, and logout. `ResourceCatalog` mirrors Domain entity metadata. `HospitalApi` provides JSON CRUD/dashboard methods and turns Problem Details into `ApiException`.

```mermaid
flowchart LR
  XAML[XAML views] --> VM[Login, Shell, Resource, Editor VMs]
  VM --> NAV[NavigationService]
  VM --> CLIENT[HospitalApi]
  CLIENT --> AUTH[AuthHeaderHandler]
  LOGIN[AuthenticationService] --> TOK[In-memory TokenStore]
  TOK --> AUTH
  LOGIN --> DEV[/API /api/dev/token/]
  AUTH --> API[Hospital API]
```

Tokens are process-memory only and cleared at logout/session failure. The authentication service currently uses the Development-only token helper; refresh is deliberately unimplemented. Therefore the desktop login design is suitable for local demonstration, not production deployment.

## 6. Authentication and authorization

Identity uses ASP.NET Core Identity for password hashing, roles, lockout, and user persistence, and OpenIddict for authorization-code + PKCE, refresh-token, and Development-only password grants. Access tokens target `hospital.api`; role claims are emitted into tokens. API policies are `DoctorOnly`, `ClinicalStaff`, `BillingStaff`, and `HospitalAdministrator`. Generic writes require administrator policy; generic reads require authentication.

Development seeds documented by the repository are `admin@hospital.local` (Admin, SuperAdmin), `user@hospital.local` (User, Patient), and `apitest@hospital.local` (APIUser, User). Their passwords are local-development fixtures, never production credentials.

```mermaid
sequenceDiagram
  actor Admin
  participant UI as Admin React
  participant B as BFF
  participant I as Identity
  participant A as API
  Admin->>UI: Sign in
  UI->>B: GET /bff/login
  B->>I: OIDC code + PKCE challenge
  I->>Admin: Identity login
  I-->>B: Authorization code
  B->>I: Exchange code
  I-->>B: access + refresh tokens
  B-->>UI: Secure HttpOnly session cookie
  UI->>A: Request via BFF/proxied session
  A->>A: Validate JWT and admin role
```

```mermaid
sequenceDiagram
  actor Patient
  participant UI as Patient React
  participant B as BFF
  participant I as Identity
  participant A as API
  Patient->>UI: Continue securely
  UI->>B: OIDC login challenge
  B->>I: Authorization code + PKCE
  I-->>B: Tokens with User/Patient roles
  B-->>UI: HttpOnly session cookie
  UI->>A: Authenticated request
  A->>A: JWT/policy check
  A-->>UI: Allowed data or 403
```

```mermaid
sequenceDiagram
  actor Staff
  participant W as WPF desktop
  participant A as API dev token endpoint
  participant I as Identity
  Staff->>W: Email and password
  W->>A: POST /api/dev/token
  A->>I: Development password grant
  I-->>A: JWT + refresh token
  A-->>W: Token response
  W->>W: Store tokens in memory
  W->>A: Bearer JWT on API calls
```

## 7. Database design

Hospital and Identity use separate PostgreSQL connection strings and migrations. All hospital entities derive from `Entity` with UUID `Id`, creation time, and optional update time. The diagram shows important implemented entities and scalar FK intent; EF explicitly configures the Invoice–Item and Prescription–Item relationships, while many other IDs are modeled as scalar columns rather than navigation/FK constraints in the current model.

```mermaid
erDiagram
  PATIENT { uuid Id PK string MedicalRecordNumber UK bool IsActive }
  DOCTOR { uuid Id PK uuid DepartmentId string LicenseNumber UK }
  APPOINTMENT { uuid Id PK uuid PatientId uuid DoctorId string Status uint Version }
  ADMISSION { uuid Id PK uuid PatientId uuid BedId string Status }
  PRESCRIPTION { uuid Id PK uuid PatientId uuid DoctorId string Status }
  PRESCRIPTION_ITEM { uuid Id PK uuid PrescriptionId FK uuid MedicationId }
  MEDICATION { uuid Id PK uuid MedicationCategoryId decimal UnitPrice }
  INVOICE { uuid Id PK uuid PatientId string InvoiceNumber UK decimal Total }
  INVOICE_ITEM { uuid Id PK uuid InvoiceId FK decimal Quantity decimal UnitPrice }
  PAYMENT { uuid Id PK uuid InvoiceId uuid PaymentMethodId decimal Amount }
  HOSPITAL_SITE { uuid Id PK string Code }
  BRANCH { uuid Id PK uuid HospitalSiteId }
  DEPARTMENT { uuid Id PK uuid BranchId }
  WARD { uuid Id PK uuid DepartmentId }
  BED { uuid Id PK uuid WardId bool IsOccupied }
  ENCOUNTER { uuid Id PK uuid PatientId uuid DoctorId }
  MEDICAL_RECORD { uuid Id PK uuid PatientId string Summary }
  LAB_ORDER { uuid Id PK uuid PatientId uuid DoctorId }
  PATIENT ||--o{ APPOINTMENT : referenced-by
  DOCTOR ||--o{ APPOINTMENT : referenced-by
  PATIENT ||--o{ ADMISSION : referenced-by
  PRESCRIPTION ||--|{ PRESCRIPTION_ITEM : owns
  MEDICATION ||--o{ PRESCRIPTION_ITEM : referenced-by
  INVOICE ||--|{ INVOICE_ITEM : owns
  INVOICE ||--o{ PAYMENT : referenced-by
  PATIENT ||--o{ ENCOUNTER : referenced-by
  PATIENT ||--o{ MEDICAL_RECORD : referenced-by
  PATIENT ||--o{ LAB_ORDER : referenced-by
```

MRN, doctor employee/license number, and invoice number are unique. Appointment has a doctor/start index and a concurrency `Version`. Patient deletion is a soft deactivation; generic deletes are physical EF deletes. Migrations also install reference seed data, functions/procedures for dashboards/search/admission/prescription/inventory, and the full entity catalog.

## 8. Business domain design

| Area | Actors | Implemented operations and surfaces |
|---|---|---|
| Hospital structure | Admin | Sites, branches, departments, rooms, wards, beds; generic Admin/WPF CRUD |
| Patients | Clinical staff, admin, patient | Unique-MRN create, search, edit, soft delete; addresses/allergies/history/insurance catalog; patient read UI |
| Workforce | Admin, clinical staff | Doctors/employees and staff specializations, departments and shifts; doctor list; generic CRUD |
| Appointments | Patient, clinical staff, admin | Create, get, reschedule, cancel; doctor-overlap validation; schedules, slots, queue/status-history catalog |
| Admissions | Clinical staff | Admit and discharge with active-state rule; bed/transfer/discharge catalog and stored procedure path |
| Clinical records | Clinical staff, patient reader | Encounters, vital signs, diagnoses, notes, records, treatment plans; mostly generic CRUD |
| Pharmacy | Doctor, pharmacist, admin | Prescription creation with items; medication and stock catalog; adjustment workflow |
| Laboratory/radiology | Clinical staff | Lab order creation; tests/results/samples and imaging catalog; generic CRUD otherwise |
| Billing/insurance | Billing staff, admin, patient reader | Invoice creation, payment with overpayment rule, invoice search; insurance/service-price catalog |
| Supply inventory | Admin | Supplies, suppliers, purchase orders/items, transactions; generic CRUD |
| Identity/system | Identity admins | Users, roles, claims; notifications, audit logs, settings, files; audit entity exists but automatic auditing is not implemented |

## 9. Business actors

```mermaid
flowchart LR
  Admin((Administrator)) --> ADM[Structure, users, resources, dashboard]
  Doctor((Doctor)) --> CLIN[Patients, appointments, prescriptions, labs]
  Staff((Nurse / clinical staff)) --> CARE[Patients, admissions, appointments, labs]
  Billing((Billing staff)) --> FIN[Invoices and payments]
  Pharmacist((Pharmacist)) --> RX[Medication inventory]
  Patient((Patient)) --> SELF[Portal, appointment request, health views, documents]
  ADM --> API[Central API policies]
  CLIN --> API
  CARE --> API
  FIN --> API
  RX --> API
  SELF --> API
```

The code defines roles broader than the shipped dedicated UIs. Doctors, nurses, billing staff, and pharmacists primarily consume authorized API workflows; the Admin UI/WPF catalog is the general operational surface. Patient self-service exists but record ownership is not yet comprehensively enforced.

## 10. End-to-end business flows

There is no public patient self-registration flow. Identity administrators can create users; hospital staff can create a `Patient` business record separately. There is currently no binding between an Identity user ID and a Patient ID.

```mermaid
sequenceDiagram
  actor Staff
  participant UI as Admin/WPF/API client
  participant API
  participant APP as Application handler
  participant DB as PostgreSQL
  Staff->>UI: Enter patient details
  UI->>API: POST patient
  API->>APP: CreatePatientCommand
  APP->>DB: Check unique MRN
  alt duplicate
    APP-->>UI: 409 Problem Details
  else valid
    APP->>DB: Insert and save
    APP-->>UI: 201 PatientDto
  end
```

```mermaid
sequenceDiagram
  actor Clinician
  participant UI as API client
  participant API
  participant APP as WorkflowHandlers
  participant DB as PostgreSQL
  Clinician->>API: Create encounter / record resource
  API->>APP: Generic command
  APP->>DB: Persist entity
  Clinician->>API: POST prescription workflow
  API->>APP: Validate prescription and people
  APP->>DB: Insert prescription + items
  API-->>Clinician: 201
  Note over UI,DB: Examination orchestration is not one implemented workflow, and clinical records are separate resources
```

```mermaid
sequenceDiagram
  actor BillingStaff
  participant API
  participant APP as WorkflowHandlers
  participant DB as PostgreSQL
  BillingStaff->>API: POST /workflows/invoices
  API->>APP: CreateInvoiceCommand
  APP->>DB: Validate patient, then insert invoice/items
  APP-->>BillingStaff: Issued invoice
  BillingStaff->>API: POST /workflows/invoices/{id}/payments
  API->>APP: MakePaymentCommand
  APP->>DB: Reject overpayment or add payment
  APP->>DB: Set PartiallyPaid or Paid
  APP-->>BillingStaff: Updated InvoiceDto
```

Admin data management and desktop operations share the same generic path: authenticate, list a resource, create/update/delete through `/api/v1/{plural-route}`, MediatR generic handler, repository/UoW, and PostgreSQL. Patient views use the same reads; they are not a separate patient database.

## 11. Appointment business flow

```mermaid
flowchart TD
  A[Patient enters patient ID, doctor ID, time and reason] --> V[Client Zod validation]
  V --> JWT[Authenticated POST /api/v1/workflows/appointments]
  JWT --> FV[FluentValidation: IDs, future start, end after start, reason]
  FV --> EXIST[Patient and doctor must exist]
  EXIST --> CONFLICT{Doctor overlaps a non-cancelled appointment?}
  CONFLICT -- Yes --> E[409 Conflict]
  CONFLICT -- No --> SAVE[Create with Scheduled status]
  SAVE --> DB[(PostgreSQL)]
  DB --> OK[201 Created]
```

Actual statuses are `Scheduled`, `Confirmed`, `CheckedIn`, `Completed`, `Cancelled`, and `NoShow`. Creation, rescheduling, and cancellation are explicit handlers. Cancellation sets `Cancelled`; rescheduling preserves status. Dedicated confirm/check-in/complete/no-show transitions and selection from an availability UI are not implemented, although schedule/slot/status-history entities exist.

## 12. API architecture

The API uses JSON, `/api/v1`, Swagger/OpenAPI, DTOs for richer workflows, and Domain entities for generic CRUD. Examples verified in source:

| Method and path | Behavior |
|---|---|
| `GET /api/v1/workflows/patients?search=&pageNumber=1&pageSize=20` | Search active patients; page size capped at 100 |
| `GET/HEAD /api/v1/workflows/patients/{id}` | Patient, ETag/Last-Modified; GET can return 304 |
| `POST /api/v1/workflows/appointments` | Create after validation/existence/conflict checks |
| `PUT /api/v1/workflows/appointments/{id}` | Reschedule |
| `DELETE /api/v1/workflows/appointments/{id}` | Business cancellation, 204 |
| `POST /api/v1/workflows/admissions/{id}/discharge` | Discharge an active admission |
| `POST /api/v1/workflows/invoices/{id}/payments` | Record payment and status |
| `POST /api/v1/workflows/inventory/adjust` | PostgreSQL inventory adjustment |
| `GET /api/v1/{resource}` | Generic paged resource list |
| `POST/PUT/DELETE /api/v1/{resource}` | Administrator-only generic mutation |
| `OPTIONS /api/v1/{resource}` | Anonymous allowed-method discovery |

Success codes include 200, 201 with Location, 204, and 304; errors use 403/404/409/422/500 Problem Details. Generic paging defaults to 1/100; patient/stored searches default to 1/20. Filtering exists for patient, appointment, and invoice search, not uniformly for every generic resource.

## 13. Cross-application flow

```mermaid
flowchart LR
  AR[Admin React] --> B[BFF]
  PR[Patient React] --> B
  B --> API[Hospital API]
  W[Windows WPF] --> API
  B --> ID[Identity]
  W -. Development token bridge .-> ID
  API --> PG[(Hospital PostgreSQL)]
  ID --> IPG[(Identity PostgreSQL)]
```

Business validation is in handlers/repositories/procedures, so browser and desktop clients do not reimplement authoritative rules. Client validation improves feedback but cannot replace server validation or policies.

## 14. Design system / UI system

React uses a shared MUI theme. Light/dark primary colors are `#006B73`/`#4FD8DF`; secondary `#536DFE`, success `#15803D`, warning `#B45309`, error `#B42318`; backgrounds are `#F4F7F9`/`#0C1418` and `#FFFFFF`/`#142127`. Spacing is 8 px, base radius 12, typography `Inter, Segoe UI, sans-serif`; headings and buttons have explicit weights. Buttons disable elevation, cards use a subtle border/shadow, rounded paper uses radius 14, text fields are small, and alerts use radius 10.

Shared components standardize responsive layouts, cards, loading/empty/error feedback, notifications, file upload, resource tables, forms, and dialogs. Layouts group navigation by domain and adapt MUI grids across breakpoints. React Hook Form/Zod supplies booking validation; API validation is surfaced from normalized errors.

WPF uses reusable application-level styles and view-model commands. Its visual language uses a dark teal `#12313A` navigation rail, aqua `#7ECFC4` accent, white content, `#536DFE` edit, and `#B42318` destructive actions, plus shared Card/Button/TextBox styles. It has reusable resource grids/editors and visible error areas, but does not share code or theme tokens with React.

## 15. Security design

Implemented controls include Identity password hashing, OpenIddict JWT validation, role policies, PKCE, HttpOnly/Secure/SameSite BFF cookie, BFF CSRF validation for unsafe requests, no browser token storage, development CORS allowlists with credentials, FluentValidation, parameterized EF/Npgsql access, correlation IDs, generic server-error masking, and basic anti-frame/content-type/referrer headers. Secrets/connection strings are blank in tracked configuration and supplied through user secrets/environment variables.

Limitations/recommendations: Development seeds and password grant must never ship; WPF needs production authorization-code/PKCE and secure token storage; patient-to-record ownership policies are essential; file access needs stronger ownership/content scanning controls; CORS and proxy routing require production review; HTTPS/key/certificate rotation, rate limiting, MFA, audit capture, data encryption/retention, consent, backup/restore, secret vaulting, and sensitive-log redaction are not demonstrated comprehensively.

## 16. CI/CD architecture

```mermaid
flowchart LR
  D[Developer] --> PR[Pull request to master]
  PR --> FAN{Path-filtered Actions}
  FAN --> B[Backend: restore/build/test + PostgreSQL]
  FAN --> A[Admin: npm ci/lint/test/build]
  FAN --> P[Patient: npm ci/lint/test/build]
  FAN --> W[Windows: restore/build/test/publish]
  B --> G{All required green}
  A --> G
  P --> G
  W --> G
  G --> M[Merge to canonical master]
  M --> MC[Master push validation]
```

Backend uses Ubuntu, .NET and PostgreSQL 16; desktop uses `windows-latest` and publishes a framework-dependent `win-x64` artifact; portals use Ubuntu and Node 24. `HospitalBackend.slnf` intentionally excludes Windows-only WPF from Linux validation. Workflows have read-only repository permissions. `master` is canonical; branch protection should require relevant checks and review, though repository settings—not YAML—ultimately enforce that policy. No deployment job is implemented.

## 17. Source-code structure

```text
/
├── src/
│   ├── Hospital.Domain/
│   ├── Hospital.Application/
│   ├── Hospital.Infrastructure/
│   ├── Hospital.Api/
│   ├── Hospital.Identity/
│   └── Hospital.Bff/
├── frontend/
│   ├── shared/
│   ├── admin-portal/
│   └── user-portal/
├── desktop/
│   ├── Hospital.Admin.Desktop/
│   └── Hospital.Admin.Desktop.Tests/
├── tests/{Hospital.UnitTests,Hospital.ArchitectureTests,Hospital.IntegrationTests}/
├── docs/
├── scripts/
├── .github/workflows/
├── HospitalManagement.sln
├── HospitalBackend.slnf
└── docker-compose.yml
```

The solution covers all .NET projects; the solution filter is Linux backend CI scope. `frontend/shared` is a local shared package. `docs` contains operating, API, database, testing, and user guides. `scripts` contains database verification.

## 18. Deployment view

```mermaid
flowchart TB
  Browser[Browser: Admin :5173 / Patient :5174] --> BFF[BFF HTTPS :7003]
  Desktop[Windows WPF process] --> API[API HTTPS :7002]
  BFF --> Identity[Identity HTTPS :7001]
  BFF --> API
  API --> HDB[(hospital_db :5432)]
  Identity --> IDB[(identity DB :5432)]
```

**Current implementation:** local Vite servers on 5173/5174, Identity 7001, API 7002, BFF 7003, PostgreSQL 5432, or supporting containers via Compose. **Possible production architecture:** managed PostgreSQL, independently deployed Identity/API/BFF, static portal hosting behind TLS, WAF/reverse proxy, managed secrets/keys, monitoring, backups, and horizontally scaled stateless API instances. None of that production topology is currently provisioned by this repository.

## 19. Data flow

```mermaid
flowchart LR
  UI[React/WPF UI] -->|HTTP DTO/entity| API[API endpoint]
  API -->|command/query| MED[MediatR pipeline]
  MED -->|write| CMD[Command handler]
  MED -->|read| QRY[Query handler]
  CMD --> DOM[Domain state/rules]
  CMD --> UOW[Repository + UoW]
  QRY --> REP[Repository/procedure query]
  UOW --> PG[(PostgreSQL)]
  REP --> PG
  PG -->|rows/JSON| REP -->|DTO/page| API -->|JSON| UI
```

CQRS is logical rather than separate physical stores: commands and queries have separate request types/handlers, but both use one hospital database. Some complex reads/writes use PostgreSQL functions/procedures.

## 20. Error-handling flow

```mermaid
flowchart TD
  REQ[Client request] --> AUTH{Authenticated/authorized?}
  AUTH -- No --> X[401 or 403]
  AUTH -- Yes --> VAL{FluentValidation passes?}
  VAL -- No --> E422[422 Problem Details + field errors]
  VAL -- Yes --> H[Handler]
  H --> RULE{Missing/conflict/business rule?}
  RULE -- Missing --> E404[404]
  RULE -- Conflict --> E409[409]
  RULE -- Rule --> R422[422]
  RULE -- No --> DB[(Database)]
  DB -->|Success| OK[200/201/204]
  DB -->|Unexpected exception| E500[Log details and return masked 500]
  X --> CLIENT[Axios/API exception normalization]
  E422 --> CLIENT
  E404 --> CLIENT
  E409 --> CLIENT
  R422 --> CLIENT
  OK --> CLIENT
  E500 --> CLIENT
```

Every API response receives an `X-Correlation-ID`; callers can supply one. React redirects 401 through refresh/login and 403 to its forbidden page. WPF presents friendly API messages and correlation IDs and has a global last-resort dialog.

## 21. Observability

Implemented: console/debug logging, per-request timing/status/correlation logs, MediatR request names and slow warnings, `/health`, `/health/ready` with DbContext check, `/health/live`, Swagger UI/OpenAPI in Development, response correlation headers, and CI test output. Not implemented: OpenTelemetry traces/metrics, centralized logs, dashboards/alerts, distributed tracing across BFF/Identity/API, audit-log population, SLOs, or production health orchestration.

## 22. Business-to-technical traceability

| Capability | User | UI | Backend | Data |
|---|---|---|---|---|
| Patient management | Clinical/admin | Admin/WPF | patient workflow + generic API | Patient and patient detail entities |
| Appointment booking | Patient/clinical | Patient form/API | appointment CQRS | Appointment, Doctor, Patient |
| Admission/discharge | Clinical staff | Admin/WPF/API | admission handlers/stored procedure | Admission, Bed |
| Prescription | Doctor | Admin/WPF/API | prescription handler/procedure | Prescription, Item, Medication |
| Lab order | Clinical staff | Admin/WPF/API | laboratory workflow | LabOrder and lab catalog |
| Billing/payment | Billing/admin | Admin/WPF/API | invoice/payment handlers | Invoice, Item, Payment |
| Inventory adjustment | Pharmacist/admin | Admin/WPF/API | inventory command/procedure | DrugInventory, StockTransaction |
| Hospital structure | Admin | Admin/WPF | generic CRUD | Site, Branch, Department, Ward, Room, Bed |
| User administration | Identity admin | Admin | Identity user/role APIs | ASP.NET Identity schema |
| Personal health viewing | Patient | Patient read-only pages | authenticated generic reads | Shared hospital entities; ownership incomplete |

## 23. Architectural decisions

- Clean Architecture isolates a large domain catalog from EF, HTTP, WPF, and React concerns and makes architecture tests meaningful.
- CQRS/MediatR gives important workflows focused validation and rules while allowing the case study’s many secondary entities to share a generic handler.
- Repository/UoW centralizes EF access and save semantics; PostgreSQL procedures demonstrate database-centric operations where useful.
- PostgreSQL was chosen consistently for relational hospital and identity data and supports Npgsql features such as `ILIKE`, JSON, and procedures.
- React/MUI provides two responsive role-oriented experiences while `frontend/shared` avoids duplicating authentication, HTTP, resource, and theme behavior.
- WPF demonstrates a Windows operational client consuming exactly the same API and rules.
- A shared Identity issuer and BFF avoid separate credential systems and keep tokens out of browser JavaScript.
- Four GitHub Actions pipelines keep platform-specific concerns isolated while protecting one canonical `master`.

## 24. Limitations and future improvements

- Add user-to-patient mapping and resource-level authorization before treating patient pages as private self-service.
- Replace generic entity binding with explicit DTOs/validators and constrained policies for sensitive resources.
- Complete appointment transitions, availability selection, status history, notifications, and transactional concurrency handling.
- Orchestrate encounters/medical records/prescriptions/labs instead of relying mainly on independent CRUD records.
- Replace static portal dashboard examples with authenticated queries and code-split large frontend bundles.
- Give WPF authorization-code/PKCE, refresh, Windows-secured token storage, and offline/session-expiry UX.
- Implement automatic audit events, file ownership/malware scanning, rate limits, MFA, key rotation, privacy/retention rules, and compliance controls.
- Add OpenTelemetry, centralized telemetry, alerting, resilience policies, cache strategy, load tests, end-to-end browser tests, and broader business-rule tests.
- Add reproducible production infrastructure, deployment workflows, migration gates, backup/restore drills, and rollback strategy.
- Refactor densely formatted source files and clarify which scalar IDs should become enforced database foreign keys/navigation relationships.

## 25. Documentation maintenance

This English document and `SYSTEM-DESIGN-AND-BUSINESS-VI.md` are structurally aligned. Update both when entities, policies, routes, ports, workflows, UI behavior, or CI change. Verify diagrams in a GitHub Mermaid renderer and never document proposed production components as implemented.
