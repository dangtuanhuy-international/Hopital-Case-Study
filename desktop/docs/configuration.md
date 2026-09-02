# Configuration

`Desktop:BackendBaseUrl` defaults to `https://localhost:7002/`; `RequestTimeoutSeconds` defaults to 30 and `PageSize` to 20. Put machine-specific, non-secret overrides in `appsettings.Development.json`. Do not store passwords, tokens, client secrets, or production certificates in these files.

The local ASP.NET development certificate must be trusted with `dotnet dev-certs https --trust`. TLS validation is not disabled by the client.
