# Testing

```powershell
dotnet test desktop/Hospital.Admin.Desktop.Tests -c Release
```

Tests cover catalog/API parity, editor validation, bearer and correlation headers, and Problem Details mapping. Desktop CI runs on `windows-latest`, restores, builds, tests, publishes `win-x64`, and uploads the publish directory. Runtime smoke testing additionally requires Identity, API, and PostgreSQL.
