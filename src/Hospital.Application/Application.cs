using System.Diagnostics;
using System.Linq.Expressions;
using FluentValidation;
using MediatR;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Hospital.Domain;

namespace Hospital.Application;

public record PagedResult<T>(IReadOnlyList<T> Items, int PageNumber, int PageSize, int TotalCount);
public record PatientDto(Guid Id, string MedicalRecordNumber, string FirstName, string LastName, DateOnly DateOfBirth, Gender Gender, string? Email, string? Phone, DateTimeOffset UpdatedAt);
public record DoctorDto(Guid Id, string EmployeeNumber, string FirstName, string LastName, Guid DepartmentId, string LicenseNumber);
public record AppointmentDto(Guid Id, Guid PatientId, Guid DoctorId, DateTimeOffset StartsAt, DateTimeOffset EndsAt, AppointmentStatus Status, string Reason);
public record AdmissionDto(Guid Id, Guid PatientId, Guid? BedId, DateTimeOffset AdmittedAt, DateTimeOffset? DischargedAt, AdmissionStatus Status, string Reason);
public record PrescriptionDto(Guid Id, Guid PatientId, Guid DoctorId, DateTimeOffset PrescribedAt, string Status);
public record LabOrderDto(Guid Id, Guid PatientId, Guid DoctorId, DateTimeOffset OrderedAt, string Status);
public record InvoiceDto(Guid Id, string InvoiceNumber, Guid PatientId, decimal Total, decimal PaidAmount, InvoiceStatus Status);
public record InventoryDto(Guid Id, Guid MedicationId, Guid BranchId, int QuantityOnHand, int ReorderLevel);

public interface IRepository<TEntity, TKey> where TEntity : Entity { Task<TEntity?> GetByIdAsync(TKey id, CancellationToken ct = default); Task<IReadOnlyList<TEntity>> GetAllAsync(CancellationToken ct = default); Task<IReadOnlyList<TEntity>> FindAsync(Expression<Func<TEntity, bool>> predicate, CancellationToken ct = default); IQueryable<TEntity> Query(); Task AddAsync(TEntity entity, CancellationToken ct = default); void Update(TEntity entity); void Remove(TEntity entity); }
public interface IPatientRepository : IRepository<Patient, Guid> { Task<Patient?> FindByMedicalRecordNumberAsync(string mrn, CancellationToken ct); Task<PagedResult<PatientDto>> SearchAsync(string? term, int page, int size, string? sort, CancellationToken ct); }
public interface IAppointmentRepository : IRepository<Appointment, Guid> { Task<bool> HasConflictAsync(Guid doctorId, DateTimeOffset start, DateTimeOffset end, Guid? excluding, CancellationToken ct); }
public interface IAdmissionRepository : IRepository<Admission, Guid> { }
public interface IInvoiceRepository : IRepository<Invoice, Guid> { }
public interface IPrescriptionRepository : IRepository<Prescription, Guid> { }
public interface IUnitOfWork { Task<int> SaveChangesAsync(CancellationToken ct = default); Task BeginTransactionAsync(CancellationToken ct = default); Task CommitTransactionAsync(CancellationToken ct = default); Task RollbackTransactionAsync(CancellationToken ct = default); }
public interface IStoredProcedureQueries
{
    Task<string> DashboardStatisticsAsync(CancellationToken ct);
    Task<IReadOnlyList<Bed>> AvailableBedsAsync(Guid? wardId, CancellationToken ct);
    Task AdjustInventoryAsync(Guid medicationId, Guid branchId, int quantity, string reason, CancellationToken ct);
    Task<string> PatientSearchAsync(string? term, int page, int size, CancellationToken ct);
    Task<string> AppointmentSearchAsync(Guid? doctorId, DateTimeOffset? from, DateTimeOffset? to, CancellationToken ct);
    Task<string> AdmissionCreateAsync(Guid patientId, Guid bedId, string reason, CancellationToken ct);
    Task<string> PrescriptionCreateAsync(Guid patientId, Guid doctorId, string itemsJson, CancellationToken ct);
    Task<string> InvoiceSearchAsync(Guid? patientId, int? status, int page, int size, CancellationToken ct);
}

public class NotFoundException(string message) : Exception(message); public class ConflictException(string message) : Exception(message); public class ForbiddenException(string message) : Exception(message);

public record CreatePatientCommand(string MedicalRecordNumber, string FirstName, string LastName, DateOnly DateOfBirth, Gender Gender, string? Email, string? Phone) : IRequest<PatientDto>;
public record UpdatePatientCommand(Guid Id, string FirstName, string LastName, string? Email, string? Phone) : IRequest<PatientDto>;
public record DeletePatientCommand(Guid Id) : IRequest;
public record GetPatientByIdQuery(Guid Id) : IRequest<PatientDto>;
public record SearchPatientsQuery(string? Search, int PageNumber = 1, int PageSize = 20, string? Sort = null) : IRequest<PagedResult<PatientDto>>;

public sealed class PatientHandlers(IPatientRepository repo, IUnitOfWork uow) : IRequestHandler<CreatePatientCommand, PatientDto>, IRequestHandler<UpdatePatientCommand, PatientDto>, IRequestHandler<DeletePatientCommand>, IRequestHandler<GetPatientByIdQuery, PatientDto>, IRequestHandler<SearchPatientsQuery, PagedResult<PatientDto>>
{
    public async Task<PatientDto> Handle(CreatePatientCommand x, CancellationToken ct) { if (await repo.FindByMedicalRecordNumberAsync(x.MedicalRecordNumber, ct) != null) throw new ConflictException("Medical record number already exists."); var p = new Patient { MedicalRecordNumber = x.MedicalRecordNumber, FirstName = x.FirstName, LastName = x.LastName, DateOfBirth = x.DateOfBirth, Gender = x.Gender, Email = x.Email, Phone = x.Phone }; await repo.AddAsync(p, ct); await uow.SaveChangesAsync(ct); return Map(p); }
    public async Task<PatientDto> Handle(UpdatePatientCommand x, CancellationToken ct) { var p = await Required(x.Id, ct); p.FirstName = x.FirstName; p.LastName = x.LastName; p.Email = x.Email; p.Phone = x.Phone; p.UpdatedAt = DateTimeOffset.UtcNow; repo.Update(p); await uow.SaveChangesAsync(ct); return Map(p); }
    public async Task Handle(DeletePatientCommand x, CancellationToken ct) { var p = await Required(x.Id, ct); p.IsActive = false; p.UpdatedAt = DateTimeOffset.UtcNow; repo.Update(p); await uow.SaveChangesAsync(ct); }
    public async Task<PatientDto> Handle(GetPatientByIdQuery x, CancellationToken ct) => Map(await Required(x.Id, ct));
    public Task<PagedResult<PatientDto>> Handle(SearchPatientsQuery x, CancellationToken ct) => repo.SearchAsync(x.Search, x.PageNumber, x.PageSize, x.Sort, ct);
    async Task<Patient> Required(Guid id, CancellationToken ct) => await repo.GetByIdAsync(id, ct) ?? throw new NotFoundException($"Patient '{id}' was not found.");
    static PatientDto Map(Patient p) => new(p.Id, p.MedicalRecordNumber, p.FirstName, p.LastName, p.DateOfBirth, p.Gender, p.Email, p.Phone, p.UpdatedAt ?? p.CreatedAt);
}

public record CreateAppointmentCommand(Guid PatientId, Guid DoctorId, DateTimeOffset StartsAt, DateTimeOffset EndsAt, string Reason) : IRequest<AppointmentDto>;
public record RescheduleAppointmentCommand(Guid Id, DateTimeOffset StartsAt, DateTimeOffset EndsAt) : IRequest<AppointmentDto>;
public record CancelAppointmentCommand(Guid Id) : IRequest;
public sealed class AppointmentHandlers(IAppointmentRepository repo, IRepository<Patient, Guid> patients, IRepository<Doctor, Guid> doctors, IUnitOfWork uow) : IRequestHandler<CreateAppointmentCommand, AppointmentDto>, IRequestHandler<RescheduleAppointmentCommand, AppointmentDto>, IRequestHandler<CancelAppointmentCommand>
{
    public async Task<AppointmentDto> Handle(CreateAppointmentCommand x, CancellationToken ct) { if (await patients.GetByIdAsync(x.PatientId, ct) == null || await doctors.GetByIdAsync(x.DoctorId, ct) == null) throw new NotFoundException("Patient or doctor not found."); if (await repo.HasConflictAsync(x.DoctorId, x.StartsAt, x.EndsAt, null, ct)) throw new ConflictException("Doctor has a conflicting appointment."); var a = new Appointment { PatientId = x.PatientId, DoctorId = x.DoctorId, StartsAt = x.StartsAt, EndsAt = x.EndsAt, Reason = x.Reason }; await repo.AddAsync(a, ct); await uow.SaveChangesAsync(ct); return Map(a); }
    public async Task<AppointmentDto> Handle(RescheduleAppointmentCommand x, CancellationToken ct) { var a = await repo.GetByIdAsync(x.Id, ct) ?? throw new NotFoundException("Appointment not found."); if (await repo.HasConflictAsync(a.DoctorId, x.StartsAt, x.EndsAt, a.Id, ct)) throw new ConflictException("Doctor has a conflicting appointment."); a.StartsAt = x.StartsAt; a.EndsAt = x.EndsAt; repo.Update(a); await uow.SaveChangesAsync(ct); return Map(a); }
    public async Task Handle(CancelAppointmentCommand x, CancellationToken ct) { var a = await repo.GetByIdAsync(x.Id, ct) ?? throw new NotFoundException("Appointment not found."); a.Status = AppointmentStatus.Cancelled; repo.Update(a); await uow.SaveChangesAsync(ct); }
    static AppointmentDto Map(Appointment a) => new(a.Id, a.PatientId, a.DoctorId, a.StartsAt, a.EndsAt, a.Status, a.Reason);
}

public record AdmitPatientCommand(Guid PatientId, Guid? BedId, string Reason) : IRequest<AdmissionDto>; public record DischargePatientCommand(Guid Id) : IRequest<AdmissionDto>;
public record CreatePrescriptionCommand(Guid PatientId, Guid DoctorId, IReadOnlyList<PrescriptionLine> Items) : IRequest<PrescriptionDto>; public record PrescriptionLine(Guid MedicationId, string Dosage, string Frequency, int DurationDays);
public record CreateLabOrderCommand(Guid PatientId, Guid DoctorId) : IRequest<LabOrderDto>;
public record CreateInvoiceCommand(Guid PatientId, IReadOnlyList<InvoiceLine> Items) : IRequest<InvoiceDto>; public record InvoiceLine(string Description, decimal Quantity, decimal UnitPrice);
public record MakePaymentCommand(Guid InvoiceId, decimal Amount, Guid PaymentMethodId) : IRequest<InvoiceDto>;
public record AdjustInventoryCommand(Guid MedicationId, Guid BranchId, int Quantity, string Reason) : IRequest;

public sealed class WorkflowHandlers(IRepository<Patient, Guid> patients, IRepository<Doctor, Guid> doctors, IAdmissionRepository admissions, IPrescriptionRepository prescriptions, IRepository<LabOrder, Guid> labs, IInvoiceRepository invoices, IRepository<Payment, Guid> payments, IStoredProcedureQueries procedures, IUnitOfWork uow) : IRequestHandler<AdmitPatientCommand, AdmissionDto>, IRequestHandler<DischargePatientCommand, AdmissionDto>, IRequestHandler<CreatePrescriptionCommand, PrescriptionDto>, IRequestHandler<CreateLabOrderCommand, LabOrderDto>, IRequestHandler<CreateInvoiceCommand, InvoiceDto>, IRequestHandler<MakePaymentCommand, InvoiceDto>, IRequestHandler<AdjustInventoryCommand>
{
    public async Task<AdmissionDto> Handle(AdmitPatientCommand x, CancellationToken ct) { await EnsurePatient(x.PatientId, ct); var a = new Admission { PatientId = x.PatientId, BedId = x.BedId, AdmittedAt = DateTimeOffset.UtcNow, Reason = x.Reason }; await admissions.AddAsync(a, ct); await uow.SaveChangesAsync(ct); return AdmissionMap(a); }
    public async Task<AdmissionDto> Handle(DischargePatientCommand x, CancellationToken ct) { var a = await admissions.GetByIdAsync(x.Id, ct) ?? throw new NotFoundException("Admission not found."); if (a.Status != AdmissionStatus.Active) throw new ConflictException("Admission is not active."); a.Status = AdmissionStatus.Discharged; a.DischargedAt = DateTimeOffset.UtcNow; admissions.Update(a); await uow.SaveChangesAsync(ct); return AdmissionMap(a); }
    public async Task<PrescriptionDto> Handle(CreatePrescriptionCommand x, CancellationToken ct) { await EnsurePeople(x.PatientId, x.DoctorId, ct); var p = new Prescription { PatientId = x.PatientId, DoctorId = x.DoctorId, PrescribedAt = DateTimeOffset.UtcNow }; p.Items = x.Items.Select(i => new PrescriptionItem { PrescriptionId = p.Id, MedicationId = i.MedicationId, Dosage = i.Dosage, Frequency = i.Frequency, DurationDays = i.DurationDays }).ToList(); await prescriptions.AddAsync(p, ct); await uow.SaveChangesAsync(ct); return new(p.Id, p.PatientId, p.DoctorId, p.PrescribedAt, p.Status); }
    public async Task<LabOrderDto> Handle(CreateLabOrderCommand x, CancellationToken ct) { await EnsurePeople(x.PatientId, x.DoctorId, ct); var l = new LabOrder { PatientId = x.PatientId, DoctorId = x.DoctorId, OrderedAt = DateTimeOffset.UtcNow }; await labs.AddAsync(l, ct); await uow.SaveChangesAsync(ct); return new(l.Id, l.PatientId, l.DoctorId, l.OrderedAt, l.Status); }
    public async Task<InvoiceDto> Handle(CreateInvoiceCommand x, CancellationToken ct) { await EnsurePatient(x.PatientId, ct); var i = new Invoice { PatientId = x.PatientId, InvoiceNumber = $"INV-{DateTime.UtcNow:yyyyMMdd}-{Guid.NewGuid():N}"[..22] }; i.Items = x.Items.Select(v => new InvoiceItem { InvoiceId = i.Id, Description = v.Description, Quantity = v.Quantity, UnitPrice = v.UnitPrice }).ToList(); i.Total = i.Items.Sum(v => v.Amount); i.Status = InvoiceStatus.Issued; await invoices.AddAsync(i, ct); await uow.SaveChangesAsync(ct); return InvoiceMap(i); }
    public async Task<InvoiceDto> Handle(MakePaymentCommand x, CancellationToken ct) { var i = await invoices.GetByIdAsync(x.InvoiceId, ct) ?? throw new NotFoundException("Invoice not found."); if (x.Amount > i.Total - i.PaidAmount) throw new BusinessRuleException("Payment exceeds outstanding balance."); await payments.AddAsync(new Payment { InvoiceId = i.Id, Amount = x.Amount, PaymentMethodId = x.PaymentMethodId }, ct); i.PaidAmount += x.Amount; i.Status = i.PaidAmount == i.Total ? InvoiceStatus.Paid : InvoiceStatus.PartiallyPaid; invoices.Update(i); await uow.SaveChangesAsync(ct); return InvoiceMap(i); }
    public Task Handle(AdjustInventoryCommand x, CancellationToken ct) => procedures.AdjustInventoryAsync(x.MedicationId, x.BranchId, x.Quantity, x.Reason, ct);
    async Task EnsurePatient(Guid id, CancellationToken ct) { if (await patients.GetByIdAsync(id, ct) == null) throw new NotFoundException("Patient not found."); }
    async Task EnsurePeople(Guid p, Guid d, CancellationToken ct) { await EnsurePatient(p, ct); if (await doctors.GetByIdAsync(d, ct) == null) throw new NotFoundException("Doctor not found."); }
    static AdmissionDto AdmissionMap(Admission a) => new(a.Id, a.PatientId, a.BedId, a.AdmittedAt, a.DischargedAt, a.Status, a.Reason); static InvoiceDto InvoiceMap(Invoice i) => new(i.Id, i.InvoiceNumber, i.PatientId, i.Total, i.PaidAmount, i.Status);
}

public sealed class CreatePatientValidator : AbstractValidator<CreatePatientCommand> { public CreatePatientValidator() { RuleFor(x => x.MedicalRecordNumber).NotEmpty().MaximumLength(32); RuleFor(x => x.FirstName).NotEmpty().MaximumLength(100); RuleFor(x => x.LastName).NotEmpty().MaximumLength(100); RuleFor(x => x.DateOfBirth).LessThanOrEqualTo(DateOnly.FromDateTime(DateTime.UtcNow)); RuleFor(x => x.Email).EmailAddress().When(x => !string.IsNullOrWhiteSpace(x.Email)); } }
public sealed class CreateAppointmentValidator : AbstractValidator<CreateAppointmentCommand> { public CreateAppointmentValidator() { RuleFor(x => x.PatientId).NotEmpty(); RuleFor(x => x.DoctorId).NotEmpty(); RuleFor(x => x.StartsAt).GreaterThan(DateTimeOffset.UtcNow.AddMinutes(-1)); RuleFor(x => x.EndsAt).GreaterThan(x => x.StartsAt); RuleFor(x => x.Reason).NotEmpty().MaximumLength(500); } }
public sealed class CreatePrescriptionValidator : AbstractValidator<CreatePrescriptionCommand> { public CreatePrescriptionValidator() { RuleFor(x => x.Items).NotEmpty(); RuleForEach(x => x.Items).ChildRules(v => { v.RuleFor(i => i.MedicationId).NotEmpty(); v.RuleFor(i => i.DurationDays).InclusiveBetween(1, 365); }); } }
public sealed class CreateInvoiceValidator : AbstractValidator<CreateInvoiceCommand> { public CreateInvoiceValidator() { RuleFor(x => x.Items).NotEmpty(); RuleForEach(x => x.Items).ChildRules(v => { v.RuleFor(i => i.Quantity).GreaterThan(0); v.RuleFor(i => i.UnitPrice).GreaterThanOrEqualTo(0); }); } }

public sealed class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators) : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull { public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct) { var failures = validators.SelectMany(v => v.Validate(request).Errors).Where(e => e != null).ToList(); if (failures.Count > 0) throw new FluentValidation.ValidationException(failures); return await next(); } }
public sealed class LoggingBehavior<TRequest, TResponse>(ILogger<LoggingBehavior<TRequest, TResponse>> log) : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull { public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct) { log.LogInformation("Handling {RequestName}", typeof(TRequest).Name); return await next(); } }
public sealed class PerformanceBehavior<TRequest, TResponse>(ILogger<PerformanceBehavior<TRequest, TResponse>> log) : IPipelineBehavior<TRequest, TResponse> where TRequest : notnull { public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct) { var sw = Stopwatch.StartNew(); var result = await next(); if (sw.ElapsedMilliseconds > 500) log.LogWarning("Slow request {RequestName} took {ElapsedMs} ms", typeof(TRequest).Name, sw.ElapsedMilliseconds); return result; } }
public static class DependencyInjection { public static IServiceCollection AddApplication(this IServiceCollection services) => services.AddMediatR(c => c.RegisterServicesFromAssembly(typeof(DependencyInjection).Assembly)).AddGenericCrudHandlers().AddValidatorsFromAssemblyContaining<CreatePatientValidator>().AddTransient(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>)).AddTransient(typeof(IPipelineBehavior<,>), typeof(LoggingBehavior<,>)).AddTransient(typeof(IPipelineBehavior<,>), typeof(PerformanceBehavior<,>)); }
