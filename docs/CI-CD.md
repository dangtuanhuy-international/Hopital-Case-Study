# CI/CD

Pull requests run four independent checks:

- **Backend CI** (`ubuntu-latest`) restores, builds, and tests `HospitalBackend.slnf`. The filter deliberately excludes WPF projects while retaining every backend and backend-test project. PostgreSQL 16 is provided as a service container.
- **Admin React CI** and **Patient React CI** (`ubuntu-latest`) use locked npm installs, lint, Vitest, and production Vite builds.
- **Windows Desktop CI** (`windows-latest`) restores/builds/tests using the same `win-x64` runtime graph, publishes the WPF app, and uploads `hospital-admin-desktop-win-x64`.

All workflows also run on pushes to `master`; desktop tag builds continue to run for `v*` tags. No workflow skips or weakens tests. Reproduce locally with:

```powershell
dotnet restore HospitalBackend.slnf
dotnet build HospitalBackend.slnf -c Release --no-restore
dotnet test HospitalBackend.slnf -c Release --no-build --no-restore

dotnet restore desktop/Hospital.Admin.Desktop.Tests/Hospital.Admin.Desktop.Tests.csproj -r win-x64
dotnet build desktop/Hospital.Admin.Desktop.Tests/Hospital.Admin.Desktop.Tests.csproj -c Release -r win-x64 --no-restore
dotnet test desktop/Hospital.Admin.Desktop.Tests/Hospital.Admin.Desktop.Tests.csproj -c Release -r win-x64 --no-build --no-restore
dotnet publish desktop/Hospital.Admin.Desktop/Hospital.Admin.Desktop.csproj -c Release -r win-x64 --no-restore -o desktop-publish --self-contained false
```
