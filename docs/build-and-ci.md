# Build and CI

## Local validation

```powershell
dotnet restore HospitalManagement.sln
dotnet build HospitalManagement.sln --no-restore
dotnet test HospitalManagement.sln --no-build --no-restore

cd frontend/admin-portal
npm ci
npm run lint
npm run test
npm run build

cd ../user-portal
npm ci
npm run lint
npm run test
npm run build
```

Copy each portal's `.env.example` to an ignored `.env.local` only when overrides are needed. Defaults proxy `/bff` to the local BFF. No real token, password, or connection string belongs in frontend environment files.

## GitHub Actions

- `backend-ci.yml` restores, builds, and tests .NET with a PostgreSQL 16 service. Configure repository secret `CI_POSTGRES_PASSWORD`.
- `admin-react-ci.yml` installs from the Admin lockfile, lints, tests, and builds.
- `user-react-ci.yml` installs from the Patient lockfile, lints, tests, and builds.

All workflows use `contents: read`. Secrets are interpolated only at runtime and must not be echoed.
