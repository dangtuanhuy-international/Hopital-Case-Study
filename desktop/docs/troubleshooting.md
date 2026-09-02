# Troubleshooting

- **Cannot connect:** start API on port 7002 and confirm `BackendBaseUrl` and the trusted HTTPS certificate.
- **Invalid credentials:** confirm Development environment, seeded users, Identity on 7001, and matching `DevTokenClientSecret` settings.
- **401/session expired:** sign in again. Tokens are intentionally not persisted.
- **403:** use an Admin/SuperAdmin identity; the API remains authoritative.
- **Validation/conflict:** correct the marked values; give support the displayed correlation reference.
- **Empty dashboard:** verify the database seed and `/api/v1/workflows/dashboard` in Swagger. No fake fallback values are used.
