# Authentication troubleshooting

| Symptom | Probable cause / diagnosis | Solution |
|---|---|---|
| `invalid_redirect_uri` | Client registration differs from `https://localhost:7003/signin-oidc` or Swagger callback | Restart Identity in Development so idempotent client seeding updates registrations; use documented ports. |
| `invalid_client` | BFF/API and Identity secrets differ | Use the checked-in Development settings or matching environment overrides. |
| `invalid_scope` | Client lacks the requested hospital scope | Restart Identity and request a registered scope such as `hospital.api`. |
| CORS error | Portal origin is not 5173/5174 or BFF is not in Development | Use documented portal URLs and confirm `ASPNETCORE_ENVIRONMENT=Development`. |
| 401 Unauthorized | Token missing, expired, wrong issuer, or BFF session expired | Inspect the Authorization header/issuer; log in again. |
| 403 Forbidden | Authenticated account lacks endpoint/portal role | Use admin for Admin routes and user for Home routes; inspect `/api/v1/auth/me`. |
| PostgreSQL connection failure | Containers are stopped or ports 5432/5433 are occupied | Run `docker compose ps`, start Compose, and check port ownership. |
| Migration failure | Database unavailable or stale failed migration | Read the first EF error, restore connectivity, then rerun `dotnet ef database update`. |
| React callback loop | BFF cookie blocked, old cookie, or wrong BFF URL | Trust HTTPS, clear localhost cookies, and confirm BFF is https://localhost:7003. |
| Token not attached | Request bypasses the shared client/BFF relay | Use `apiClient` and `/bff/api/`; inspect the BFF request in browser network tools. |
| HTTPS certificate error | Development certificate is absent/untrusted | Run `dotnet dev-certs https --clean` then `dotnet dev-certs https --trust`. |

For every issue, compare running URLs with [Local development](LOCAL-DEVELOPMENT.md), inspect Identity/API/BFF console logs, and retry the smallest probe (`/health`, token, `/api/v1/auth/me`) in that order.
