# API

All business routes are versioned below `/api/v1`. The API returns 201 + Location for creation, 204 for deletion/options, 401/403 for security, 404 for missing aggregates, 409 for conflicts, 422 for validation/business rules, and RFC 7807 on errors. `X-Correlation-ID` is accepted or generated and returned. Patient reads support ETag and Last-Modified.

Stored routines are isolated in `IStoredProcedureQueries`; controllers contain no SQL. Dashboard and inventory are routine-backed. Patient, appointment, admission, prescription, laboratory, and billing handlers use repositories/UoW and explicit projections.
