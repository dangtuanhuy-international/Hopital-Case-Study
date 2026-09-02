# Local Development Login Credentials

These deterministic accounts are created only when `ASPNETCORE_ENVIRONMENT=Development`. `Hospital.Identity` creates or repairs them idempotently at startup. They are sample credentials, not production secrets.

| Client | Username | Password | Roles |
|---|---|---|---|
| Admin Portal | `admin@hospital.local` | `Admin@123456` | Admin, SuperAdmin |
| Windows Desktop | `admin@hospital.local` | `Admin@123456` | Admin, SuperAdmin |
| Patient Portal | `user@hospital.local` | `User@1234567` | User, Patient |
| Swagger/API | `apitest@hospital.local` | `ApiTest@123456` | APIUser, User |

The Admin and Patient portals authenticate through the BFF authorization-code + PKCE flow. Swagger uses the public `hospital-swagger` client. The desktop Development login uses `POST /api/dev/token`; that helper is not mapped in Production.

Connection strings and confidential client secrets must be supplied through .NET User Secrets or environment variables. They must never be committed to `appsettings*.json`.
