# Database

`hospital_db` stores approximately 70 business tables across organization, people, scheduling, admission, clinical, pharmacy, laboratory, radiology, billing, surgery, inventory, notification, audit, and settings. `hospital_identity_db` stores ASP.NET Core Identity and OpenIddict clients, authorizations, scopes, tokens, and grants. EF uses snake_case names, UTC timestamps, decimal precision, unique business identifiers, and targeted indexes.

Migration commands:

```powershell
dotnet ef migrations add <Name> --project src/Hospital.Infrastructure --startup-project src/Hospital.Api --context HospitalDbContext --output-dir Migrations
dotnet ef database update --project src/Hospital.Infrastructure --startup-project src/Hospital.Api --context HospitalDbContext
dotnet ef migrations add <Name> --project src/Hospital.Identity --startup-project src/Hospital.Identity --context ApplicationDbContext --output-dir Data/Migrations
dotnet ef database update --project src/Hospital.Identity --startup-project src/Hospital.Identity --context ApplicationDbContext
```

The initial hospital migration owns `sp_patient_search`, `sp_patient_get_by_id`, `sp_appointment_search`, `sp_doctor_schedule_get`, `sp_available_beds_get`, `sp_invoice_calculate_total`, `sp_dashboard_statistics`, `sp_inventory_adjust`, and `sp_discharge_patient`. Calls use typed Npgsql parameters.
