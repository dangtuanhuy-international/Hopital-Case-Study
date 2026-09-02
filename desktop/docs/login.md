# Desktop Login Guide

The username/password screen calls the API's Development-only `/api/dev/token` helper. That helper validates credentials through the real OpenIddict password grant and returns a real API token. It is not mapped in Production. Tokens are held only for the current process and cleared at logout.

Local seeded identities:

| Email | Password | Roles |
|---|---|---|
| admin@hospital.local | Admin@123456 | Admin, SuperAdmin |
| user@hospital.local | User@1234567 | User, Patient |
| apitest@hospital.local | ApiTest@123456 | APIUser, User |

Use the administrator account for desktop CRUD. These are repository Development seeds, never production credentials. Identity must run on port 7001 and API on 7002; both require the same configured `Authentication:DevTokenClientSecret`. A 401 usually means the token expired, the API audience is wrong, or Identity/API are not sharing the expected Development configuration. Confirm the flow in Swagger with `hospital-swagger` or POST `/api/dev/token` in Postman.

Production desktop authentication requires registering a public native client and implementing system-browser Authorization Code + PKCE. Do not enable password grants or copy the confidential Development secret into the desktop executable.
