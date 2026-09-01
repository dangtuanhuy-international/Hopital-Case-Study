namespace Hospital.Domain;

public abstract class Entity { public Guid Id { get; set; } = Guid.NewGuid(); public DateTimeOffset CreatedAt { get; set; } = DateTimeOffset.UtcNow; public DateTimeOffset? UpdatedAt { get; set; } }
public abstract class DomainException(string message) : Exception(message);
public sealed class BusinessRuleException(string message) : DomainException(message);
public enum Gender { Unknown, Female, Male, Other }
public enum AppointmentStatus { Scheduled, Confirmed, CheckedIn, Completed, Cancelled, NoShow }
public enum AdmissionStatus { Active, Discharged, Transferred }
public enum InvoiceStatus { Draft, Issued, PartiallyPaid, Paid, Cancelled }

public sealed class Patient : Entity
{
    public string MedicalRecordNumber { get; set; } = ""; public string FirstName { get; set; } = ""; public string LastName { get; set; } = "";
    public DateOnly DateOfBirth { get; set; }
    public Gender Gender { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public bool IsActive { get; set; } = true; public List<PatientAddress> Addresses { get; set; } = []; public List<PatientAllergy> Allergies { get; set; } = [];
    public string FullName => $"{FirstName} {LastName}".Trim();
}
public sealed class Doctor : Entity { public string EmployeeNumber { get; set; } = ""; public string FirstName { get; set; } = ""; public string LastName { get; set; } = ""; public Guid DepartmentId { get; set; } public string LicenseNumber { get; set; } = ""; public bool IsActive { get; set; } = true; }
public sealed class Appointment : Entity { public Guid PatientId { get; set; } public Guid DoctorId { get; set; } public DateTimeOffset StartsAt { get; set; } public DateTimeOffset EndsAt { get; set; } public AppointmentStatus Status { get; set; } = AppointmentStatus.Scheduled; public string Reason { get; set; } = ""; public uint Version { get; set; } }
public sealed class Admission : Entity { public Guid PatientId { get; set; } public Guid? BedId { get; set; } public DateTimeOffset AdmittedAt { get; set; } public DateTimeOffset? DischargedAt { get; set; } public AdmissionStatus Status { get; set; } = AdmissionStatus.Active; public string Reason { get; set; } = ""; }
public sealed class Prescription : Entity { public Guid PatientId { get; set; } public Guid DoctorId { get; set; } public DateTimeOffset PrescribedAt { get; set; } public string Status { get; set; } = "Active"; public List<PrescriptionItem> Items { get; set; } = []; }
public sealed class PrescriptionItem : Entity { public Guid PrescriptionId { get; set; } public Guid MedicationId { get; set; } public string Dosage { get; set; } = ""; public string Frequency { get; set; } = ""; public int DurationDays { get; set; } }
public sealed class LabOrder : Entity { public Guid PatientId { get; set; } public Guid DoctorId { get; set; } public DateTimeOffset OrderedAt { get; set; } public string Status { get; set; } = "Ordered"; }
public sealed class Invoice : Entity { public string InvoiceNumber { get; set; } = ""; public Guid PatientId { get; set; } public decimal Total { get; set; } public decimal PaidAmount { get; set; } public InvoiceStatus Status { get; set; } = InvoiceStatus.Draft; public List<InvoiceItem> Items { get; set; } = []; }
public sealed class InvoiceItem : Entity { public Guid InvoiceId { get; set; } public string Description { get; set; } = ""; public decimal Quantity { get; set; } public decimal UnitPrice { get; set; } public decimal Amount => Quantity * UnitPrice; }
public sealed class Medication : Entity { public string Code { get; set; } = ""; public string Name { get; set; } = ""; public Guid MedicationCategoryId { get; set; } public decimal UnitPrice { get; set; } }
public sealed class DrugInventory : Entity { public Guid MedicationId { get; set; } public Guid BranchId { get; set; } public int QuantityOnHand { get; set; } public int ReorderLevel { get; set; } }
public sealed class Bed : Entity { public Guid WardId { get; set; } public string Number { get; set; } = ""; public bool IsOccupied { get; set; } }

// Supporting aggregates are intentionally small but persisted, relational hospital concepts.
public sealed class HospitalSite : Entity { public string Name { get; set; } = ""; public string Code { get; set; } = ""; }
public sealed class Branch : Entity { public Guid HospitalSiteId { get; set; } public string Name { get; set; } = ""; }
public sealed class Department : Entity { public Guid BranchId { get; set; } public string Name { get; set; } = ""; }
public sealed class Room : Entity { public Guid DepartmentId { get; set; } public string Number { get; set; } = ""; }
public sealed class Ward : Entity { public Guid DepartmentId { get; set; } public string Name { get; set; } = ""; }
public sealed class MedicalSpecialty : Entity { public string Name { get; set; } = ""; }
public sealed class PatientAddress : Entity { public Guid PatientId { get; set; } public string Line1 { get; set; } = ""; public string City { get; set; } = ""; }
public sealed class EmergencyContact : Entity { public Guid PatientId { get; set; } public string Name { get; set; } = ""; public string Phone { get; set; } = ""; }
public sealed class PatientInsurance : Entity { public Guid PatientId { get; set; } public Guid InsuranceProviderId { get; set; } public string PolicyNumber { get; set; } = ""; }
public sealed class PatientAllergy : Entity { public Guid PatientId { get; set; } public string Allergen { get; set; } = ""; public string Severity { get; set; } = ""; }
public sealed class PatientMedicalHistory : Entity { public Guid PatientId { get; set; } public string Condition { get; set; } = ""; }
public sealed class PatientIdentifier : Entity { public Guid PatientId { get; set; } public string Type { get; set; } = ""; public string Value { get; set; } = ""; }
public sealed class Employee : Entity { public string EmployeeNumber { get; set; } = ""; public string Name { get; set; } = ""; public string Kind { get; set; } = ""; }
public sealed class Nurse : Entity { public Guid EmployeeId { get; set; } public string LicenseNumber { get; set; } = ""; }
public sealed class Pharmacist : Entity { public Guid EmployeeId { get; set; } public string LicenseNumber { get; set; } = ""; }
public sealed class Technician : Entity { public Guid EmployeeId { get; set; } public string Discipline { get; set; } = ""; }
public sealed class Receptionist : Entity { public Guid EmployeeId { get; set; } }
public sealed class EmployeeAddress : Entity { public Guid EmployeeId { get; set; } public string Line1 { get; set; } = ""; }
public sealed class EmployeeShift : Entity { public Guid EmployeeId { get; set; } public DateTimeOffset StartsAt { get; set; } public DateTimeOffset EndsAt { get; set; } }
public sealed class StaffDepartment : Entity { public Guid EmployeeId { get; set; } public Guid DepartmentId { get; set; } }
public sealed class AppointmentStatusHistory : Entity { public Guid AppointmentId { get; set; } public AppointmentStatus Status { get; set; } }
public sealed class AppointmentType : Entity { public string Name { get; set; } = ""; public int DurationMinutes { get; set; } }
public sealed class DoctorSchedule : Entity { public Guid DoctorId { get; set; } public DayOfWeek Day { get; set; } }
public sealed class ScheduleSlot : Entity { public Guid DoctorScheduleId { get; set; } public TimeOnly StartsAt { get; set; } public TimeOnly EndsAt { get; set; } }
public sealed class WaitingQueue : Entity { public Guid AppointmentId { get; set; } public int Position { get; set; } }
public sealed class Discharge : Entity { public Guid AdmissionId { get; set; } public string Summary { get; set; } = ""; }
public sealed class BedAssignment : Entity { public Guid AdmissionId { get; set; } public Guid BedId { get; set; } public DateTimeOffset From { get; set; } public DateTimeOffset? To { get; set; } }
public sealed class WardTransfer : Entity { public Guid AdmissionId { get; set; } public Guid FromWardId { get; set; } public Guid ToWardId { get; set; } }
public sealed class Encounter : Entity { public Guid PatientId { get; set; } public Guid DoctorId { get; set; } public DateTimeOffset OccurredAt { get; set; } }
public sealed class VitalSign : Entity { public Guid EncounterId { get; set; } public decimal Temperature { get; set; } public int Pulse { get; set; } }
public sealed class Diagnosis : Entity { public Guid EncounterId { get; set; } public Guid DiagnosisCodeId { get; set; } }
public sealed class DiagnosisCode : Entity { public string Code { get; set; } = ""; public string Description { get; set; } = ""; }
public sealed class ClinicalProcedure : Entity { public Guid EncounterId { get; set; } public Guid ProcedureCodeId { get; set; } }
public sealed class ProcedureCode : Entity { public string Code { get; set; } = ""; public string Description { get; set; } = ""; }
public sealed class ClinicalNote : Entity { public Guid EncounterId { get; set; } public string Text { get; set; } = ""; }
public sealed class MedicalRecord : Entity { public Guid PatientId { get; set; } public string Summary { get; set; } = ""; }
public sealed class TreatmentPlan : Entity { public Guid PatientId { get; set; } public string Goal { get; set; } = ""; }
public sealed class TreatmentPlanItem : Entity { public Guid TreatmentPlanId { get; set; } public string Instruction { get; set; } = ""; }
public sealed class MedicationCategory : Entity { public string Name { get; set; } = ""; }
public sealed class DrugManufacturer : Entity { public string Name { get; set; } = ""; }
public sealed class PharmacyStockTransaction : Entity { public Guid DrugInventoryId { get; set; } public int Quantity { get; set; } public string Reason { get; set; } = ""; }
public sealed class DrugInteraction : Entity { public Guid MedicationAId { get; set; } public Guid MedicationBId { get; set; } public string Effect { get; set; } = ""; }
public sealed class LabOrderItem : Entity { public Guid LabOrderId { get; set; } public Guid LabTestId { get; set; } }
public sealed class LabTest : Entity { public string Code { get; set; } = ""; public string Name { get; set; } = ""; }
public sealed class LabResult : Entity { public Guid LabOrderItemId { get; set; } public string Value { get; set; } = ""; }
public sealed class LabReferenceRange : Entity { public Guid LabTestId { get; set; } public string Range { get; set; } = ""; }
public sealed class LabSample : Entity { public Guid LabOrderId { get; set; } public string Barcode { get; set; } = ""; }
public sealed class ImagingOrder : Entity { public Guid PatientId { get; set; } public Guid ImagingTypeId { get; set; } }
public sealed class ImagingResult : Entity { public Guid ImagingOrderId { get; set; } public string Findings { get; set; } = ""; }
public sealed class ImagingType : Entity { public string Name { get; set; } = ""; }
public sealed class Payment : Entity { public Guid InvoiceId { get; set; } public decimal Amount { get; set; } public Guid PaymentMethodId { get; set; } }
public sealed class PaymentMethod : Entity { public string Name { get; set; } = ""; }
public sealed class InsuranceClaim : Entity { public Guid InvoiceId { get; set; } public string ClaimNumber { get; set; } = ""; }
public sealed class InsuranceClaimItem : Entity { public Guid InsuranceClaimId { get; set; } public Guid InvoiceItemId { get; set; } }
public sealed class ServicePrice : Entity { public string ServiceCode { get; set; } = ""; public decimal Price { get; set; } }
public sealed class InsuranceProvider : Entity { public string Name { get; set; } = ""; }
public sealed class Surgery : Entity { public Guid PatientId { get; set; } public DateTimeOffset ScheduledAt { get; set; } }
public sealed class SurgeryTeamMember : Entity { public Guid SurgeryId { get; set; } public Guid EmployeeId { get; set; } public string Role { get; set; } = ""; }
public sealed class OperatingRoom : Entity { public string Number { get; set; } = ""; }
public sealed class SurgerySchedule : Entity { public Guid SurgeryId { get; set; } public Guid OperatingRoomId { get; set; } }
public sealed class MedicalSupply : Entity { public string Code { get; set; } = ""; public string Name { get; set; } = ""; }
public sealed class Supplier : Entity { public string Name { get; set; } = ""; }
public sealed class PurchaseOrder : Entity { public Guid SupplierId { get; set; } public string Number { get; set; } = ""; }
public sealed class PurchaseOrderItem : Entity { public Guid PurchaseOrderId { get; set; } public Guid MedicalSupplyId { get; set; } public int Quantity { get; set; } }
public sealed class InventoryTransaction : Entity { public Guid MedicalSupplyId { get; set; } public int Quantity { get; set; } }
public sealed class Notification : Entity { public string RecipientId { get; set; } = ""; public string Message { get; set; } = ""; }
public sealed class NotificationTemplate : Entity { public string Code { get; set; } = ""; public string Body { get; set; } = ""; }
public sealed class AuditLog : Entity { public string? UserId { get; set; } public string Action { get; set; } = ""; public string EntityName { get; set; } = ""; public string EntityId { get; set; } = ""; public string? CorrelationId { get; set; } public string? ChangedFields { get; set; } }
public sealed class SystemSetting : Entity { public string Key { get; set; } = ""; public string Value { get; set; } = ""; }
