# Architecture

## Authentication flows

```text
React Admin (5173) ---> Hospital BFF (7003) ---> IdentityServer (7001)
        ^                       |                       |
        |                       | Authorization Code   |
        | HttpOnly cookie       | + PKCE               |
        |                       v                       |
        +--------------- Access Token -----------------+
                                |
                                v
                         Hospital API (7002)
```

The Home Portal on port 5174 uses the same BFF and Authorization Code + PKCE flow. Tokens remain in the server-side authentication ticket; browser JavaScript receives only the secure session cookie and profile claims. The BFF attaches the access token when relaying `/bff/api/*`. The Admin portal requires `Admin`, `HospitalAdmin`, or `SuperAdmin`; the Home portal requires `User` or `Patient`. Backend policies remain authoritative.

The dependency graph is `Domain <- Application <- Infrastructure <- API`; web projects never leak into inner layers. Modules share one deployment/database but organize behavior by aggregate through commands and queries. Cross-aggregate admission, prescription, billing, and inventory workflows live in application handlers. MediatR validation, structured logging, and slow-request measurement are cross-cutting behaviors. EF changes produce audit rows.

Identity is a separate bounded context and database. OpenIddict was selected as a maintained, standards-compliant identity-server implementation without Duende's production license dependency. The BFF holds access/refresh tokens in an encrypted server authentication cookie, applies antiforgery to unsafe relayed methods, and only returns user claims/profile data.

## Windows desktop client

```text
React User Portal   React Admin Portal   WPF Admin Desktop
        \                 |                 /
                    Existing Backend APIs
                              |
                       Application Layer
                              |
               Repository / Dapper / Stored Procedures
                              |
                          PostgreSQL
```

The WPF client uses the existing API/domain contracts and never connects directly to PostgreSQL. Its Development login reuses the real Identity/OpenIddict token helper; production native-client PKCE registration remains a deployment concern.
