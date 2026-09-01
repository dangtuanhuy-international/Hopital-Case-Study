using FluentAssertions;
using FluentValidation;
using Hospital.Application;
using Hospital.Domain;
namespace Hospital.UnitTests;

public sealed class ValidationTests
{
    [Fact] public void Patient_validator_rejects_future_birth_date() { IValidator<CreatePatientCommand> validator = new CreatePatientValidator(); var result = validator.Validate(new CreatePatientCommand("", "", "", DateOnly.FromDateTime(DateTime.UtcNow.AddDays(1)), Gender.Unknown, "bad", null)); result.IsValid.Should().BeFalse(); result.Errors.Should().HaveCountGreaterThan(3); }
    [Fact] public void Appointment_validator_rejects_reversed_interval() { var now = DateTimeOffset.UtcNow.AddHours(1); IValidator<CreateAppointmentCommand> validator = new CreateAppointmentValidator(); validator.Validate(new CreateAppointmentCommand(Guid.NewGuid(), Guid.NewGuid(), now, now.AddMinutes(-5), "visit")).IsValid.Should().BeFalse(); }
    [Fact] public void Prescription_validator_requires_items() { IValidator<CreatePrescriptionCommand> validator = new CreatePrescriptionValidator(); validator.Validate(new CreatePrescriptionCommand(Guid.NewGuid(), Guid.NewGuid(), Array.Empty<PrescriptionLine>())).IsValid.Should().BeFalse(); }
    [Fact] public void Invoice_validator_rejects_negative_price() { IValidator<CreateInvoiceCommand> validator = new CreateInvoiceValidator(); validator.Validate(new CreateInvoiceCommand(Guid.NewGuid(), new[] { new InvoiceLine("test", 1, -1) })).IsValid.Should().BeFalse(); }
    [Fact] public void Patient_full_name_is_normalized() { new Patient { FirstName = "Ada", LastName = "Lovelace" }.FullName.Should().Be("Ada Lovelace"); }
}
