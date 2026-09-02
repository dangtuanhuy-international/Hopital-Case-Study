# Hospital Case Study: Thiết kế hệ thống và kiến trúc nghiệp vụ

> Nguồn tham chiếu: nhánh `master` tại commit `a7a4e242910c2ffbc10350b8662f3fe64da5485b`, được rà soát ngày 02/09/2026. Tài liệu mô tả đúng phần đã triển khai; nội dung ghi “tương lai” chỉ là đề xuất.

## 1. Tổng quan hệ thống

Hospital One là hệ thống mẫu quản lý bệnh viện đa kênh, minh họa quản trị vận hành, cổng thông tin người bệnh, các API nghiệp vụ lâm sàng/tài chính, định danh dùng chung, lưu trữ PostgreSQL và kiểm tra tự động. Đây chưa phải hệ thống bệnh án điện tử sẵn sàng cho môi trường sản xuất.

| Thành phần | Mục đích và người dùng |
|---|---|
| Hospital API | Biên REST trung tâm, thực thi quy tắc nghiệp vụ cho mọi ứng dụng đã xác thực |
| Hospital Identity | ASP.NET Core Identity/OpenIddict; đăng nhập, người dùng, vai trò, claim |
| BFF | Quản lý phiên OIDC và token thay cho hai ứng dụng trình duyệt |
| Admin React | Quản trị viên; dashboard, danh tính, tệp và CRUD tài nguyên diện rộng |
| Patient React | Người bệnh; dashboard, đặt lịch, xem tài nguyên sức khỏe, tệp, hồ sơ |
| Windows desktop | Ứng dụng quản trị WPF; dashboard và CRUD theo metadata |
| PostgreSQL | CSDL bệnh viện và định danh tách biệt; migration EF Core và procedure |
| GitHub Actions | Kiểm tra Backend, Admin, Patient và Windows quanh nhánh `master` |

```mermaid
flowchart TB
  Admin[Quản trị / tài chính / nhân viên lâm sàng]
  Patient[Người bệnh]
  DesktopUser[Quản trị viên Windows]
  Admin --> AdminUI[Cổng Admin React]
  Patient --> PatientUI[Cổng Patient React]
  DesktopUser --> WPF[Desktop WPF]
  AdminUI --> BFF[Hospital BFF]
  PatientUI --> BFF
  BFF --> Identity[Hospital Identity / OpenIddict]
  BFF --> API[Hospital REST API]
  WPF --> API
  API --> Identity
  API --> HospitalDB[(Hospital PostgreSQL)]
  Identity --> IdentityDB[(Identity PostgreSQL)]
```

## 2. Kiến trúc hệ thống

```mermaid
flowchart TB
  subgraph Presentation[Trình bày]
    AR[Admin React] ~~~ PR[Patient React] ~~~ WD[WPF Desktop]
    API[ASP.NET Core API] ~~~ ID[Identity] ~~~ BFF[BFF]
  end
  subgraph Application[Ứng dụng]
    CQRS[Command, query, DTO]
    MED[MediatR behavior và handler]
    PORTS[Interface Repository và Unit of Work]
  end
  subgraph Domain[Miền nghiệp vụ]
    ENT[Entity, enum, ngoại lệ nghiệp vụ]
  end
  subgraph Infrastructure[Hạ tầng]
    EF[EF Core repository và Unit of Work]
    SP[Adapter PostgreSQL procedure]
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

`Hospital.Domain` không phụ thuộc hạ tầng. `Hospital.Application` phụ thuộc Domain và khai báo các port. `Hospital.Infrastructure` hiện thực port bằng EF Core/Npgsql; `Hospital.Api` lắp ghép toàn bộ. Nhờ đảo ngược phụ thuộc, handler chỉ biết abstraction còn persistence hướng phụ thuộc vào trong. Identity và BFF là host độc lập, không phải layer của Clean Architecture.

## 3. Thiết kế Backend

- ASP.NET Core cung cấp controller workflow có version và minimal API CRUD sinh từ metadata dưới `/api/v1`.
- MediatR tách command/query khỏi HTTP. FluentValidation, logging và cảnh báo yêu cầu chậm (>500 ms) tạo thành pipeline ứng dụng.
- `IRepository<TEntity,TKey>` hỗ trợ đọc, truy vấn, thêm, sửa, xóa. Repository chuyên biệt xử lý tìm người bệnh, MRN và xung đột lịch bác sĩ. `IUnitOfWork` quản lý lưu EF và transaction.
- `HospitalDbContext` dùng Npgsql/EF Core. Hosted initializer áp dụng migration và dữ liệu tham chiếu khi khởi động. Thiết kế migration nhận cấu hình từ user secrets/biến môi trường.
- `ApiExceptionHandler` ánh xạ 404/409/422/403/500 thành Problem Details.
- Middleware correlation, đo thời gian và security header chạy trước xác thực/phân quyền. Swagger/OAuth, CORS và cầu nối token dev chỉ bật ở Development; health endpoint luôn tồn tại.

```mermaid
sequenceDiagram
  participant C as Client
  participant A as API endpoint
  participant M as MediatR pipeline
  participant H as Handler
  participant R as Repository
  participant U as UnitOfWork
  participant P as PostgreSQL
  C->>A: HTTP request + thông tin xác thực
  A->>M: Command hoặc query
  M->>M: Validate, log, đo thời gian
  M->>H: Handle
  H->>R: Đọc/thay đổi aggregate
  R->>P: Truy vấn EF có tham số
  H->>U: SaveChanges nếu ghi
  U->>P: Commit
  H-->>A: DTO/entity
  A-->>C: 2xx hoặc Problem Details
```

## 4. Thiết kế Frontend

Hai ứng dụng Vite/React/TypeScript dùng chung `frontend/shared`: theme/component MUI, trạng thái phiên/UI bằng Zustand, TanStack Query, guard React Router, Axios, metadata tài nguyên, mẫu Zod/react-hook-form và thông báo.

Admin có các route đăng nhập, dashboard, `resources/:route`, người dùng/vai trò Identity, tệp và trang trạng thái. Catalog bao phủ vận hành bệnh viện; `ResourcePage` dùng chung cho phân trang, form, bảng/dialog và CRUD. Số liệu tổng quan lấy từ backend, nhưng chuỗi dữ liệu biểu đồ xu hướng hiện là dữ liệu minh họa tĩnh.

Patient có dashboard, đặt lịch, `health/:route` chỉ đọc, tệp, hồ sơ và trang trạng thái. Form đặt lịch hiện yêu cầu UUID người bệnh/bác sĩ và gửi command thật. Các thẻ số liệu dashboard hiện là ví dụ tĩnh. Guard yêu cầu vai trò `User` hoặc `Patient`, nhưng API chưa nhất quán giới hạn bản ghi theo chính người bệnh đăng nhập; đây là khoảng trống riêng tư quan trọng.

Axios thêm correlation ID và CSRF cho thao tác ghi, chỉ cho phép một lần refresh dùng chung sau 401, chuyển 403 sang trang cấm và chuẩn hóa lỗi. Trình duyệt chỉ giữ cookie BFF ngầm và profile trong bộ nhớ, không lưu access token vào local/session storage.

## 5. Thiết kế Windows Desktop

Desktop được xây bằng **WPF trên .NET 8**, theo phong cách MVVM, dùng host/DI, `HttpClientFactory` và XAML. `LoginWindow` mở trước; `MainWindow` có dashboard, điều hướng theo nhóm, bảng/editor tài nguyên sinh từ metadata, phân trang và đăng xuất. `ResourceCatalog` phản chiếu các entity Domain. `HospitalApi` cung cấp CRUD JSON/dashboard và chuyển Problem Details thành `ApiException`.

```mermaid
flowchart LR
  XAML[XAML view] --> VM[Login, Shell, Resource, Editor VM]
  VM --> NAV[NavigationService]
  VM --> CLIENT[HospitalApi]
  CLIENT --> AUTH[AuthHeaderHandler]
  LOGIN[AuthenticationService] --> TOK[TokenStore trong bộ nhớ]
  TOK --> AUTH
  LOGIN --> DEV[/API /api/dev/token/]
  AUTH --> API[Hospital API]
```

Token chỉ nằm trong bộ nhớ tiến trình và bị xóa khi đăng xuất/hết phiên. Dịch vụ đăng nhập hiện dùng endpoint token chỉ có ở Development; refresh chưa được triển khai. Vì vậy cơ chế này phù hợp chạy local, chưa phù hợp production.

## 6. Thiết kế xác thực và phân quyền

Identity dùng ASP.NET Core Identity để hash mật khẩu, quản lý role/lockout/người dùng và OpenIddict cho authorization code + PKCE, refresh token cùng password grant chỉ ở Development. Access token có audience `hospital.api` và chứa role. API có policy `DoctorOnly`, `ClinicalStaff`, `BillingStaff`, `HospitalAdministrator`. Ghi bằng generic CRUD yêu cầu quản trị viên; đọc generic yêu cầu đã xác thực.

Tài khoản seed Development: `admin@hospital.local` (Admin, SuperAdmin), `user@hospital.local` (User, Patient), `apitest@hospital.local` (APIUser, User). Đây chỉ là dữ liệu local, tuyệt đối không dùng production.

```mermaid
sequenceDiagram
  actor Admin as Quản trị viên
  participant UI as Admin React
  participant B as BFF
  participant I as Identity
  participant A as API
  Admin->>UI: Đăng nhập
  UI->>B: GET /bff/login
  B->>I: OIDC code + PKCE challenge
  I->>Admin: Màn hình Identity
  I-->>B: Authorization code
  B->>I: Đổi code lấy token
  I-->>B: Access + refresh token
  B-->>UI: Cookie phiên Secure HttpOnly
  UI->>A: Yêu cầu qua phiên BFF
  A->>A: Kiểm tra JWT và role admin
```

```mermaid
sequenceDiagram
  actor Patient as Người bệnh
  participant UI as Patient React
  participant B as BFF
  participant I as Identity
  participant A as API
  Patient->>UI: Tiếp tục đăng nhập
  UI->>B: OIDC challenge
  B->>I: Authorization code + PKCE
  I-->>B: Token role User/Patient
  B-->>UI: Cookie phiên HttpOnly
  UI->>A: Yêu cầu đã xác thực
  A->>A: Kiểm tra JWT/policy
  A-->>UI: Dữ liệu hoặc 403
```

```mermaid
sequenceDiagram
  actor Staff as Nhân viên
  participant W as WPF desktop
  participant A as API dev token endpoint
  participant I as Identity
  Staff->>W: Email và mật khẩu
  W->>A: POST /api/dev/token
  A->>I: Password grant Development
  I-->>A: JWT + refresh token
  A-->>W: Token response
  W->>W: Lưu token trong bộ nhớ
  W->>A: Bearer JWT khi gọi API
```

## 7. Thiết kế cơ sở dữ liệu

Hospital và Identity có connection string/migration PostgreSQL riêng. Mọi entity bệnh viện kế thừa `Entity` gồm UUID `Id`, thời điểm tạo và thời điểm cập nhật tùy chọn. Sơ đồ sau thể hiện các entity quan trọng và ý nghĩa FK logic. EF cấu hình quan hệ rõ cho Invoice–Item và Prescription–Item; nhiều ID khác hiện chỉ là cột scalar, chưa phải navigation/FK constraint trong model.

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

MRN, mã nhân viên/số giấy phép bác sĩ và số hóa đơn là duy nhất. Appointment có index bác sĩ/thời gian bắt đầu và `Version` cho concurrency. Xóa Patient là vô hiệu hóa mềm; xóa generic là xóa vật lý bằng EF. Migration còn cài dữ liệu tham chiếu, function/procedure cho dashboard, tìm kiếm, nhập viện, kê đơn và kho.

## 8. Thiết kế miền nghiệp vụ

| Phân hệ | Tác nhân | Nghiệp vụ và bề mặt đã triển khai |
|---|---|---|
| Cơ cấu bệnh viện | Admin | Cơ sở, chi nhánh, khoa, phòng, buồng, giường; CRUD Admin/WPF |
| Người bệnh | Lâm sàng, admin, patient | Tạo MRN duy nhất, tìm/sửa/vô hiệu hóa; catalog địa chỉ/dị ứng/tiền sử/bảo hiểm; UI chỉ đọc |
| Nhân sự | Admin, lâm sàng | Bác sĩ/nhân viên, chuyên môn nhân sự, khoa và ca; danh sách bác sĩ; CRUD generic |
| Lịch hẹn | Patient, lâm sàng, admin | Tạo, xem, đổi lịch, hủy; chặn trùng lịch; catalog lịch/slot/hàng đợi/lịch sử |
| Nhập viện | Lâm sàng | Nhập/xuất viện với quy tắc trạng thái Active; catalog giường/chuyển buồng |
| Hồ sơ lâm sàng | Lâm sàng, patient đọc | Encounter, sinh hiệu, chẩn đoán, ghi chú, bệnh án, phác đồ; chủ yếu CRUD generic |
| Dược | Bác sĩ, dược sĩ, admin | Kê đơn có dòng thuốc; catalog thuốc/tồn kho; điều chỉnh kho |
| Xét nghiệm/chẩn đoán ảnh | Lâm sàng | Tạo lab order; catalog test/kết quả/mẫu và imaging; phần còn lại generic |
| Tài chính/bảo hiểm | Tài chính, admin, patient đọc | Tạo hóa đơn, thanh toán có chặn vượt dư nợ, tìm hóa đơn; catalog bảo hiểm/giá |
| Vật tư | Admin | Vật tư, nhà cung cấp, đơn mua/dòng đơn, giao dịch; CRUD generic |
| Danh tính/hệ thống | Identity admin | Người dùng, role, claim; thông báo, audit, setting, file; chưa tự động ghi AuditLog |

## 9. Tác nhân nghiệp vụ

```mermaid
flowchart LR
  Admin((Quản trị viên)) --> ADM[Cơ cấu, user, tài nguyên, dashboard]
  Doctor((Bác sĩ)) --> CLIN[Người bệnh, lịch hẹn, đơn thuốc, xét nghiệm]
  Staff((Điều dưỡng / nhân viên lâm sàng)) --> CARE[Người bệnh, nhập viện, lịch hẹn, xét nghiệm]
  Billing((Nhân viên tài chính)) --> FIN[Hóa đơn và thanh toán]
  Pharmacist((Dược sĩ)) --> RX[Tồn kho thuốc]
  Patient((Người bệnh)) --> SELF[Portal, yêu cầu lịch, dữ liệu sức khỏe, tài liệu]
  ADM --> API[Policy API trung tâm]
  CLIN --> API
  CARE --> API
  FIN --> API
  RX --> API
  SELF --> API
```

Code định nghĩa nhiều role hơn số UI chuyên biệt. Bác sĩ, điều dưỡng, tài chính và dược sĩ chủ yếu sử dụng workflow API đã phân quyền; Admin/WPF là bề mặt vận hành tổng quát. Patient self-service đã có nhưng quyền sở hữu bản ghi chưa được áp dụng đầy đủ.

## 10. Luồng nghiệp vụ đầu-cuối

Không có chức năng người bệnh tự đăng ký công khai. Identity admin có thể tạo user; nhân viên bệnh viện tạo bản ghi `Patient` riêng. Hiện chưa có liên kết giữa Identity user ID và Patient ID.

```mermaid
sequenceDiagram
  actor Staff as Nhân viên
  participant UI as Admin/WPF/API client
  participant API
  participant APP as Application handler
  participant DB as PostgreSQL
  Staff->>UI: Nhập thông tin người bệnh
  UI->>API: POST patient
  API->>APP: CreatePatientCommand
  APP->>DB: Kiểm tra MRN duy nhất
  alt MRN trùng
    APP-->>UI: 409 Problem Details
  else Hợp lệ
    APP->>DB: Insert và save
    APP-->>UI: 201 PatientDto
  end
```

```mermaid
sequenceDiagram
  actor Clinician as Nhân viên lâm sàng
  participant UI as API client
  participant API
  participant APP as Application handler
  participant DB as PostgreSQL
  Clinician->>API: Tạo encounter / medical record
  API->>APP: Generic command
  APP->>DB: Lưu entity
  Clinician->>API: POST prescription workflow
  API->>APP: Kiểm tra đơn thuốc và người liên quan
  APP->>DB: Insert đơn thuốc + dòng thuốc
  API-->>Clinician: 201
  Note over UI,DB: Chưa có workflow khám bệnh tổng hợp, dữ liệu lâm sàng là các resource riêng
```

```mermaid
sequenceDiagram
  actor BillingStaff as Nhân viên tài chính
  participant API
  participant APP as WorkflowHandlers
  participant DB as PostgreSQL
  BillingStaff->>API: POST /workflows/invoices
  API->>APP: CreateInvoiceCommand
  APP->>DB: Kiểm tra patient rồi insert hóa đơn/dòng
  APP-->>BillingStaff: Hóa đơn Issued
  BillingStaff->>API: POST /workflows/invoices/{id}/payments
  API->>APP: MakePaymentCommand
  APP->>DB: Chặn trả vượt hoặc thêm Payment
  APP->>DB: Đặt PartiallyPaid hoặc Paid
  APP-->>BillingStaff: InvoiceDto mới
```

Quản trị dữ liệu bằng Admin và WPF cùng đi qua một đường: xác thực, đọc tài nguyên, tạo/sửa/xóa `/api/v1/{plural-route}`, generic MediatR handler, repository/UoW và PostgreSQL. Patient cũng đọc từ CSDL chung, không có CSDL người bệnh riêng.

## 11. Luồng nghiệp vụ lịch hẹn

```mermaid
flowchart TD
  A[Nhập patient ID, doctor ID, thời gian, lý do] --> V[Zod phía client]
  V --> JWT[POST có xác thực /api/v1/workflows/appointments]
  JWT --> FV[FluentValidation: ID, tương lai, thời điểm kết thúc, lý do]
  FV --> EXIST[Patient và Doctor phải tồn tại]
  EXIST --> CONFLICT{Trùng lịch bác sĩ với lịch chưa hủy?}
  CONFLICT -- Có --> E[409 Conflict]
  CONFLICT -- Không --> SAVE[Tạo trạng thái Scheduled]
  SAVE --> DB[(PostgreSQL)]
  DB --> OK[201 Created]
```

Trạng thái thực tế: `Scheduled`, `Confirmed`, `CheckedIn`, `Completed`, `Cancelled`, `NoShow`. Handler riêng hỗ trợ tạo, đổi lịch và hủy. Hủy đặt `Cancelled`; đổi lịch giữ nguyên trạng thái. Chưa có endpoint chuyển trạng thái confirm/check-in/complete/no-show và UI chọn slot khả dụng, dù đã có entity schedule/slot/status-history.

## 12. Kiến trúc API

API dùng JSON, prefix `/api/v1`, Swagger/OpenAPI, DTO cho workflow giàu nghiệp vụ và Domain entity cho generic CRUD.

| Method và đường dẫn | Hành vi |
|---|---|
| `GET /api/v1/workflows/patients?search=&pageNumber=1&pageSize=20` | Tìm Patient active, page tối đa 100 |
| `GET/HEAD /api/v1/workflows/patients/{id}` | Patient, ETag/Last-Modified; GET có thể trả 304 |
| `POST /api/v1/workflows/appointments` | Tạo sau validation/tồn tại/xung đột |
| `PUT /api/v1/workflows/appointments/{id}` | Đổi lịch |
| `DELETE /api/v1/workflows/appointments/{id}` | Hủy nghiệp vụ, trả 204 |
| `POST /api/v1/workflows/admissions/{id}/discharge` | Xuất một ca đang Active |
| `POST /api/v1/workflows/invoices/{id}/payments` | Ghi thanh toán và trạng thái |
| `POST /api/v1/workflows/inventory/adjust` | Điều chỉnh kho qua PostgreSQL |
| `GET /api/v1/{resource}` | Danh sách generic có phân trang |
| `POST/PUT/DELETE /api/v1/{resource}` | Generic mutation chỉ dành admin |
| `OPTIONS /api/v1/{resource}` | Công khai danh sách method |

Mã thành công gồm 200, 201 + Location, 204, 304; lỗi dùng Problem Details 403/404/409/422/500. Generic paging mặc định 1/100, tìm patient/stored mặc định 1/20. Chỉ patient, appointment và invoice có tìm/lọc chuyên biệt; không phải resource nào cũng có.

## 13. Luồng liên ứng dụng

```mermaid
flowchart LR
  AR[Admin React] --> B[BFF]
  PR[Patient React] --> B
  B --> API[Hospital API]
  W[Windows WPF] --> API
  B --> ID[Identity]
  W -. Cầu nối token Development .-> ID
  API --> PG[(Hospital PostgreSQL)]
  ID --> IPG[(Identity PostgreSQL)]
```

Validation nghiệp vụ nằm trong handler/repository/procedure, nên client web và desktop không nhân bản quy tắc có thẩm quyền. Validation client chỉ cải thiện trải nghiệm, không thay thế validation và policy phía server.

## 14. Design System / hệ thống giao diện

React dùng theme MUI chung. Primary sáng/tối là `#006B73`/`#4FD8DF`; secondary `#536DFE`, success `#15803D`, warning `#B45309`, error `#B42318`; nền `#F4F7F9`/`#0C1418`, paper `#FFFFFF`/`#142127`. Spacing 8 px, radius cơ sở 12, font `Inter, Segoe UI, sans-serif`; heading/button có weight riêng. Button tắt elevation, card có viền/bóng nhẹ, rounded paper radius 14, text field kích thước small, alert radius 10.

Component dùng chung chuẩn hóa responsive layout, card, trạng thái loading/empty/error, notification, tải tệp, bảng tài nguyên, form và dialog. Điều hướng nhóm theo miền và MUI Grid thích ứng breakpoint. React Hook Form/Zod kiểm tra form lịch hẹn; lỗi API chuẩn hóa được hiển thị cho người dùng.

WPF có style cấp ứng dụng và command view-model dùng lại. Ngôn ngữ hình ảnh gồm thanh điều hướng teal đậm `#12313A`, điểm nhấn aqua `#7ECFC4`, nền trắng, nút sửa `#536DFE`, xóa `#B42318`, cùng Card/Button/TextBox style. Grid/editor dùng chung và vùng lỗi rõ ràng; token theme không dùng chung mã với React.

## 15. Thiết kế bảo mật

Đã triển khai: hash mật khẩu Identity, kiểm tra JWT OpenIddict, policy theo role, PKCE, cookie BFF HttpOnly/Secure/SameSite, CSRF trên thao tác ghi, không lưu token trong JavaScript, CORS allowlist Development có credentials, FluentValidation, EF/Npgsql có tham số, correlation ID, che chi tiết lỗi 500 và các header chống frame/sniff/referrer. Secret/connection string trong file tracked để trống và được cấp qua user secrets/biến môi trường.

Hạn chế/khuyến nghị: không đưa tài khoản seed/password grant ra production; WPF cần authorization code/PKCE và kho token an toàn; bắt buộc bổ sung ownership patient-record; file cần kiểm soát chủ sở hữu/quét mã độc; rà soát CORS/proxy; chưa minh họa đầy đủ TLS/key rotation, rate limit, MFA, audit capture, mã hóa/retention, consent, backup/restore, secret vault và che dữ liệu nhạy cảm trong log.

## 16. Kiến trúc CI/CD

```mermaid
flowchart LR
  D[Developer] --> PR[Pull request vào master]
  PR --> FAN{GitHub Actions theo path}
  FAN --> B[Backend: restore/build/test + PostgreSQL]
  FAN --> A[Admin: npm ci/lint/test/build]
  FAN --> P[Patient: npm ci/lint/test/build]
  FAN --> W[Windows: restore/build/test/publish]
  B --> G{Tất cả check bắt buộc xanh}
  A --> G
  P --> G
  W --> G
  G --> M[Merge vào master chuẩn]
  M --> MC[Kiểm tra push master]
```

Backend chạy Ubuntu, .NET và PostgreSQL 16; desktop chạy `windows-latest`, xuất artifact framework-dependent `win-x64`; portal dùng Ubuntu/Node 24. `HospitalBackend.slnf` loại WPF khỏi Linux CI. Workflow chỉ có quyền đọc repository. `master` là nguồn chuẩn; branch protection nên bắt buộc review/check phù hợp, nhưng được thực thi trong cấu hình repository chứ không nằm trong YAML. Chưa có job deployment.

## 17. Cấu trúc mã nguồn

```text
/
├── src/
│   ├── Hospital.Domain/
│   ├── Hospital.Application/
│   ├── Hospital.Infrastructure/
│   ├── Hospital.Api/
│   ├── Hospital.Identity/
│   └── Hospital.Bff/
├── frontend/{shared,admin-portal,user-portal}/
├── desktop/{Hospital.Admin.Desktop,Hospital.Admin.Desktop.Tests}/
├── tests/{Hospital.UnitTests,Hospital.ArchitectureTests,Hospital.IntegrationTests}/
├── docs/
├── scripts/
├── .github/workflows/
├── HospitalManagement.sln
├── HospitalBackend.slnf
└── docker-compose.yml
```

Solution chứa toàn bộ dự án .NET; solution filter là phạm vi backend CI trên Linux. `frontend/shared` là package cục bộ dùng chung. `docs` chứa tài liệu vận hành, API, database, test và hướng dẫn người dùng; `scripts` chứa kiểm tra database.

## 18. Góc nhìn triển khai

```mermaid
flowchart TB
  Browser[Browser: Admin :5173 / Patient :5174] --> BFF[BFF HTTPS :7003]
  Desktop[Tiến trình Windows WPF] --> API[API HTTPS :7002]
  BFF --> Identity[Identity HTTPS :7001]
  BFF --> API
  API --> HDB[(hospital_db :5432)]
  Identity --> IDB[(identity DB :5432)]
```

**Hiện tại:** Vite local ở 5173/5174, Identity 7001, API 7002, BFF 7003, PostgreSQL 5432 hoặc container hỗ trợ qua Compose. **Kiến trúc production có thể áp dụng:** PostgreSQL managed, triển khai riêng Identity/API/BFF, host portal tĩnh sau TLS, reverse proxy/WAF, secret/key managed, monitoring, backup và API stateless scale-out. Repository chưa provision topology production này.

## 19. Luồng dữ liệu

```mermaid
flowchart LR
  UI[React/WPF UI] -->|HTTP DTO/entity| API[API endpoint]
  API -->|command/query| MED[MediatR pipeline]
  MED -->|ghi| CMD[Command handler]
  MED -->|đọc| QRY[Query handler]
  CMD --> DOM[Trạng thái/quy tắc Domain]
  CMD --> UOW[Repository + UoW]
  QRY --> REP[Repository/procedure query]
  UOW --> PG[(PostgreSQL)]
  REP --> PG
  PG -->|row/JSON| REP -->|DTO/page| API -->|JSON| UI
```

CQRS mang tính logic, không tách kho vật lý: command/query có kiểu yêu cầu/handler riêng nhưng cùng dùng một hospital database. Một số thao tác phức tạp dùng function/procedure PostgreSQL.

## 20. Luồng xử lý lỗi

```mermaid
flowchart TD
  REQ[Yêu cầu client] --> AUTH{Đã xác thực/phân quyền?}
  AUTH -- Không --> X[401 hoặc 403]
  AUTH -- Có --> VAL{FluentValidation đạt?}
  VAL -- Không --> E422[422 Problem Details + lỗi trường]
  VAL -- Có --> H[Handler]
  H --> RULE{Thiếu/xung đột/vi phạm nghiệp vụ?}
  RULE -- Thiếu --> E404[404]
  RULE -- Xung đột --> E409[409]
  RULE -- Vi phạm --> R422[422]
  RULE -- Không --> DB[(Database)]
  DB -->|Thành công| OK[200/201/204]
  DB -->|Ngoại lệ bất ngờ| E500[Log chi tiết và trả 500 đã che]
  X --> CLIENT[Chuẩn hóa lỗi Axios/API]
  E422 --> CLIENT
  E404 --> CLIENT
  E409 --> CLIENT
  R422 --> CLIENT
  OK --> CLIENT
  E500 --> CLIENT
```

Mọi phản hồi API có `X-Correlation-ID`; client có thể cấp trước. React thử refresh/đăng nhập lại khi 401 và chuyển trang cấm khi 403. WPF hiển thị thông báo thân thiện/correlation ID và có dialog chặn cuối cùng cho lỗi UI bất ngờ.

## 21. Khả năng quan sát

Đã có: log console/debug, log thời gian/trạng thái/correlation từng request, tên MediatR request và cảnh báo chậm, `/health`, `/health/ready` có DbContext check, `/health/live`, Swagger/OpenAPI ở Development, correlation header và output test CI. Chưa có: OpenTelemetry trace/metric, log tập trung, dashboard/cảnh báo, distributed trace xuyên BFF/Identity/API, tự động ghi AuditLog, SLO hay điều phối health production.

## 22. Truy vết nghiệp vụ sang kỹ thuật

| Năng lực | Người dùng | UI | Backend | Dữ liệu |
|---|---|---|---|---|
| Quản lý người bệnh | Lâm sàng/admin | Admin/WPF | patient workflow + generic API | Patient và chi tiết |
| Đặt lịch | Patient/lâm sàng | Patient/API | appointment CQRS | Appointment, Doctor, Patient |
| Nhập/xuất viện | Lâm sàng | Admin/WPF/API | handler/procedure admission | Admission, Bed |
| Kê đơn | Bác sĩ | Admin/WPF/API | handler/procedure prescription | Prescription, Item, Medication |
| Chỉ định xét nghiệm | Lâm sàng | Admin/WPF/API | laboratory workflow | LabOrder và catalog lab |
| Hóa đơn/thanh toán | Tài chính/admin | Admin/WPF/API | invoice/payment handler | Invoice, Item, Payment |
| Điều chỉnh kho | Dược sĩ/admin | Admin/WPF/API | command/procedure inventory | DrugInventory, StockTransaction |
| Cơ cấu bệnh viện | Admin | Admin/WPF | generic CRUD | Site, Branch, Department, Ward, Room, Bed |
| Quản trị user | Identity admin | Admin | Identity user/role API | Schema ASP.NET Identity |
| Xem dữ liệu cá nhân | Patient | Trang chỉ đọc | Generic read đã xác thực | Dữ liệu chung; ownership chưa hoàn chỉnh |

## 23. Quyết định kiến trúc

- Clean Architecture tách catalog domain lớn khỏi EF, HTTP, WPF, React và cho phép architecture test có ý nghĩa.
- CQRS/MediatR dành validation/quy tắc rõ cho workflow quan trọng, trong khi nhiều entity phụ dùng chung generic handler.
- Repository/UoW tập trung truy cập EF và save; procedure PostgreSQL minh họa xử lý hướng database khi phù hợp.
- PostgreSQL dùng nhất quán cho hospital/identity, đồng thời hỗ trợ `ILIKE`, JSON và procedure qua Npgsql.
- React/MUI tạo hai trải nghiệm responsive theo vai trò; `frontend/shared` tránh lặp auth, HTTP, resource và theme.
- WPF minh họa client vận hành Windows dùng đúng API/quy tắc chung.
- Identity chung và BFF tránh nhiều hệ credential, đồng thời giữ token khỏi JavaScript trình duyệt.
- Bốn pipeline GitHub Actions cô lập mối quan tâm từng nền tảng và bảo vệ một `master` chuẩn.

## 24. Hạn chế và hướng phát triển

- Bổ sung ánh xạ user–patient và authorization cấp tài nguyên trước khi coi Patient portal là self-service riêng tư.
- Thay entity binding generic bằng DTO/validator/policy rõ cho tài nguyên nhạy cảm.
- Hoàn thiện transition lịch hẹn, chọn slot, status history, notification và concurrency transaction.
- Điều phối encounter/bệnh án/đơn thuốc/lab thay vì chủ yếu các bản ghi CRUD rời.
- Thay dữ liệu dashboard tĩnh bằng query theo người dùng và chia nhỏ bundle frontend lớn.
- Nâng WPF lên authorization code/PKCE, refresh, kho token an toàn Windows và UX hết phiên/offline.
- Tự động audit, kiểm soát ownership/quét file, rate limit, MFA, key rotation, privacy/retention/compliance.
- Thêm OpenTelemetry, telemetry tập trung, cảnh báo, resilience, cache, load test, E2E browser và test quy tắc sâu hơn.
- Thêm hạ tầng production tái tạo được, deploy workflow, migration gate, diễn tập backup/restore và rollback.
- Refactor các file nguồn đang định dạng quá cô đặc; xác định scalar ID nào cần FK/navigation thực sự.

## 25. Bảo trì tài liệu

Tài liệu này và `SYSTEM-DESIGN-AND-BUSINESS.md` đồng bộ cấu trúc. Khi entity, policy, route, port, workflow, UI hay CI thay đổi, phải cập nhật cả hai; kiểm tra sơ đồ bằng Mermaid renderer của GitHub và không mô tả hạ tầng đề xuất như tính năng đã có.
