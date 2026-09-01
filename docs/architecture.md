# Architecture

The dependency graph is `Domain <- Application <- Infrastructure <- API`; web projects never leak into inner layers. Modules share one deployment/database but organize behavior by aggregate through commands and queries. Cross-aggregate admission, prescription, billing, and inventory workflows live in application handlers. MediatR validation, structured logging, and slow-request measurement are cross-cutting behaviors. EF changes produce audit rows.

Identity is a separate bounded context and database. OpenIddict was selected as a maintained, standards-compliant identity-server implementation without Duende's production license dependency. The BFF holds access/refresh tokens in an encrypted server authentication cookie, applies antiforgery to unsafe relayed methods, and only returns user claims/profile data.
