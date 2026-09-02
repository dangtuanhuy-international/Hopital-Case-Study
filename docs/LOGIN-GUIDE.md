# Login guide

**These credentials are for LOCAL DEVELOPMENT ONLY.** They are seeded only when `ASPNETCORE_ENVIRONMENT=Development`.

| Application | Username | Password | Roles |
|---|---|---|---|
| Admin Portal | admin@hospital.local | Admin@123456 | Admin, SuperAdmin |
| Home Portal | user@hospital.local | User@1234567 | User, Patient |
| API testing | apitest@hospital.local | ApiTest@123456 | APIUser, User |

Open the Admin Portal at http://localhost:5173 or Home Portal at http://localhost:5174 and continue to IdentityServer. IdentityServer itself is https://localhost:7001. Logout uses the portal profile/logout action, clears the BFF session, and completes the IdentityServer logout flow.

For `invalid_client`, verify the BFF Development secret. For `invalid_redirect_uri`, use the exact URLs above. A 403 means login succeeded but the account lacks the portal role; use the matching account from the table. Clear localhost cookies if an old session persists.
