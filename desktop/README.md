# Hospital Admin Desktop

Windows administration client for the existing Hospital Management APIs. It targets .NET 8 WPF, follows MVVM, uses dependency injection and `IHttpClientFactory`, and never connects to PostgreSQL directly.

## Features

- Real Development IdentityServer login through `POST /api/dev/token`; access tokens remain in memory.
- Stored-function-backed operational dashboard.
- Metadata-driven list, details/edit, create, update, delete, search, sort, refresh, and paging for the 81 business resources already exposed by the API.
- Central bearer-token/correlation handler and friendly RFC 7807 error mapping.
- Fluent-inspired native WPF theme, responsive minimum size, busy states, validation, and confirmations.

## Run

Start PostgreSQL, Identity (`https://localhost:7001`), and API (`https://localhost:7002`) as described in [Development](docs/development.md), then:

```powershell
dotnet run --project desktop/Hospital.Admin.Desktop
```

Local administrator: `admin@hospital.local` / `Admin@123456` (Development seed only). Configuration is in `Hospital.Admin.Desktop/appsettings*.json`.

```powershell
dotnet build desktop/Hospital.Admin.Desktop -c Release
dotnet test desktop/Hospital.Admin.Desktop.Tests -c Release
dotnet publish desktop/Hospital.Admin.Desktop -c Release -r win-x64 --self-contained false -o desktop-publish
```

See [architecture](docs/architecture.md), [installation](docs/installation.md), [configuration](docs/configuration.md), [login](docs/login.md), [API integration](docs/api-integration.md), [testing](docs/testing.md), [troubleshooting](docs/troubleshooting.md), and the [Vietnamese user guide](docs/HUONG-DAN-SU-DUNG.md). Windows CI publishes a `hospital-admin-desktop-win-x64` artifact.
