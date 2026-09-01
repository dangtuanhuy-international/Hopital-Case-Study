using System.Text.Json;
using Hospital.Application;

namespace Hospital.Api;

public static class StoredProcedureEndpoints
{
    public sealed record AdmissionRequest(Guid PatientId, Guid BedId, string Reason);
    public sealed record PrescriptionRequest(Guid PatientId, Guid DoctorId, JsonElement Items);

    public static IEndpointRouteBuilder MapStoredProcedureWorkflows(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/v1/workflows/stored").RequireAuthorization().WithTags("Stored procedure workflows");
        group.MapGet("/patients", async (string? term, int? page, int? size, IStoredProcedureQueries sp, CancellationToken ct) => Json(await sp.PatientSearchAsync(term, page ?? 1, size ?? 20, ct)));
        group.MapGet("/appointments", async (Guid? doctorId, DateTimeOffset? from, DateTimeOffset? to, IStoredProcedureQueries sp, CancellationToken ct) => Json(await sp.AppointmentSearchAsync(doctorId, from, to, ct)));
        group.MapGet("/beds/available", async (Guid? wardId, IStoredProcedureQueries sp, CancellationToken ct) => Results.Ok(await sp.AvailableBedsAsync(wardId, ct)));
        group.MapPost("/admissions", async (AdmissionRequest request, IStoredProcedureQueries sp, CancellationToken ct) => Json(await sp.AdmissionCreateAsync(request.PatientId, request.BedId, request.Reason, ct))).RequireAuthorization("ClinicalStaff");
        group.MapPost("/prescriptions", async (PrescriptionRequest request, IStoredProcedureQueries sp, CancellationToken ct) => Json(await sp.PrescriptionCreateAsync(request.PatientId, request.DoctorId, request.Items.GetRawText(), ct))).RequireAuthorization("DoctorOnly");
        group.MapGet("/invoices", async (Guid? patientId, int? status, int? page, int? size, IStoredProcedureQueries sp, CancellationToken ct) => Json(await sp.InvoiceSearchAsync(patientId, status, page ?? 1, size ?? 20, ct))).RequireAuthorization("BillingStaff");
        return app;
    }

    static IResult Json(string value) => Results.Text(value, "application/json");
}
