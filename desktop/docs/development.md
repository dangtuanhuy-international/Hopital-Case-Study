# Development

```powershell
docker compose up -d
dotnet restore HospitalManagement.sln
dotnet ef database update --project src/Hospital.Infrastructure --startup-project src/Hospital.Api --context HospitalDbContext
dotnet ef database update --project src/Hospital.Identity --startup-project src/Hospital.Identity --context ApplicationDbContext
dotnet run --project src/Hospital.Identity
dotnet run --project src/Hospital.Api
dotnet run --project desktop/Hospital.Admin.Desktop
```

Before running, configure the root README user secrets, including matching Development token-client secrets. Verify `https://localhost:7002/swagger`, then sign in as the local administrator. Keep View logic UI-only; add API behavior to services and state/commands to view models.
