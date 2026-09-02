# Windows Desktop Guide

The administration desktop is a .NET 8 WPF client. Start PostgreSQL, Identity, and API first, then run:

```powershell
dotnet run --project desktop/Hospital.Admin.Desktop
```

Sign in with `admin@hospital.local` / `Admin@123456`. The client calls `https://localhost:7002`, keeps its access token only in process memory, attaches bearer and correlation headers centrally, and returns to login on 401. Dashboard data is real API/stored-procedure data. Resource screens provide paging, sorting, loaded-page search, create, edit, and guarded deletion for all 81 business resources.

If login fails, verify Identity at `https://localhost:7001`, API health at `https://localhost:7002/health`, matching Development client secrets in User Secrets, and a trusted local HTTPS certificate.
