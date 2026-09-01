# Authentication

Identity uses authorization code + PKCE and optional refresh tokens. API audience is `hospital.api`; scopes partition patient, clinical, billing, and administration access. Seed roles map to `DoctorOnly`, `ClinicalStaff`, `BillingStaff`, and `HospitalAdministrator` policies. Login/logout/access-denied/error/account pages come from ASP.NET Core Identity UI. Development signing/encryption certificates are ephemeral and must be replaced by managed keys in production.

The BFF's `__Host-HospitalBff` cookie is Secure, HttpOnly, and SameSite=Lax. Unsafe proxy requests require the token returned from `/bff/csrf` in `X-CSRF-TOKEN`. Production should store data-protection keys externally and move all client/password values to a secret manager.
