# API Integration

Collections use `GET /api/v1/{route}?pageNumber=&pageSize=` and return `PagedResult`. Items use GET, POST, PUT, and DELETE on the existing generic routes. Dashboard uses `GET /api/v1/workflows/dashboard`, backed by `sp_dashboard_statistics`.

The handler adds `Authorization: Bearer` and `X-Correlation-ID`. RFC 7807 responses map 400/401/403/404/409/422/500 to user-facing messages; correlation IDs remain visible for support. Nested collection properties are shown as counts and are intentionally not edited by the generic scalar form; workflow-specific aggregate creation remains available through the backend/portal.
