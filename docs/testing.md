# Testing

`Hospital.UnitTests` checks domain rules and FluentValidation. `Hospital.ArchitectureTests` enforces inner-layer dependencies. `Hospital.IntegrationTests` uses `WebApplicationFactory` to verify anonymous OPTIONS/liveness and protected API behavior; Testcontainers.PostgreSql is referenced for database scenarios when Docker is available.

Run `dotnet test HospitalManagement.sln`. To diagnose Docker tests, first run `docker info` and `docker compose up -d`.
