# Desktop API Coverage

Generated from `docs/table-api-mapping.md` on 2026-09-02. Generic CRUD screens support GET/POST/PUT/DELETE, search of the loaded page, sort, refresh, and pagination.

| Module | Desktop Screen | HTTP Method | API Endpoint | Backend Handler | Database Table | Stored Procedure | Status |
|---|---|---|---|---|---|---|---|
| Admissions | Admission | GET/POST/PUT/DELETE | /api/v1/admissions | GenericCrudHandler<Admission> | admissions | Existing stored workflow | Implemented |
| Appointments | Appointment | GET/POST/PUT/DELETE | /api/v1/appointments | GenericCrudHandler<Appointment> | appointments | Existing stored workflow | Implemented |
| Appointments | AppointmentStatusHistory | GET/POST/PUT/DELETE | /api/v1/appointment-status-histories | GenericCrudHandler<AppointmentStatusHistory> | appointment_status_history | â€” | Implemented |
| Appointments | AppointmentType | GET/POST/PUT/DELETE | /api/v1/appointment-types | GenericCrudHandler<AppointmentType> | appointment_type | â€” | Implemented |
| System | AuditLog | GET/POST/PUT/DELETE | /api/v1/audit-logs | GenericCrudHandler<AuditLog> | audit_log | â€” | Implemented |
| Admissions | Bed | GET/POST/PUT/DELETE | /api/v1/beds | GenericCrudHandler<Bed> | bed | â€” | Implemented |
| Admissions | BedAssignment | GET/POST/PUT/DELETE | /api/v1/bed-assignments | GenericCrudHandler<BedAssignment> | bed_assignment | â€” | Implemented |
| System | Branch | GET/POST/PUT/DELETE | /api/v1/branchs | GenericCrudHandler<Branch> | branch | â€” | Implemented |
| Clinical | ClinicalNote | GET/POST/PUT/DELETE | /api/v1/clinical-notes | GenericCrudHandler<ClinicalNote> | clinical_note | â€” | Implemented |
| Clinical | ClinicalProcedure | GET/POST/PUT/DELETE | /api/v1/clinical-procedures | GenericCrudHandler<ClinicalProcedure> | clinical_procedure | â€” | Implemented |
| System | Department | GET/POST/PUT/DELETE | /api/v1/departments | GenericCrudHandler<Department> | department | â€” | Implemented |
| Clinical | Diagnosis | GET/POST/PUT/DELETE | /api/v1/diagnosises | GenericCrudHandler<Diagnosis> | diagnosis | â€” | Implemented |
| Clinical | DiagnosisCode | GET/POST/PUT/DELETE | /api/v1/diagnosis-codes | GenericCrudHandler<DiagnosisCode> | diagnosis_code | â€” | Implemented |
| Admissions | Discharge | GET/POST/PUT/DELETE | /api/v1/discharges | GenericCrudHandler<Discharge> | discharge | â€” | Implemented |
| Employees | Doctor | GET/POST/PUT/DELETE | /api/v1/doctors | GenericCrudHandler<Doctor> | doctors | â€” | Implemented |
| Appointments | DoctorSchedule | GET/POST/PUT/DELETE | /api/v1/doctor-schedules | GenericCrudHandler<DoctorSchedule> | doctor_schedule | â€” | Implemented |
| Pharmacy | DrugInteraction | GET/POST/PUT/DELETE | /api/v1/drug-interactions | GenericCrudHandler<DrugInteraction> | drug_interaction | â€” | Implemented |
| Pharmacy | DrugInventory | GET/POST/PUT/DELETE | /api/v1/drug-inventories | GenericCrudHandler<DrugInventory> | drug_inventories | Existing stored workflow | Implemented |
| Pharmacy | DrugManufacturer | GET/POST/PUT/DELETE | /api/v1/drug-manufacturers | GenericCrudHandler<DrugManufacturer> | drug_manufacturer | â€” | Implemented |
| Clinical | EmergencyContact | GET/POST/PUT/DELETE | /api/v1/emergency-contacts | GenericCrudHandler<EmergencyContact> | emergency_contact | â€” | Implemented |
| Employees | Employee | GET/POST/PUT/DELETE | /api/v1/employees | GenericCrudHandler<Employee> | employee | â€” | Implemented |
| Employees | EmployeeAddress | GET/POST/PUT/DELETE | /api/v1/employee-addresses | GenericCrudHandler<EmployeeAddress> | employee_address | â€” | Implemented |
| Employees | EmployeeShift | GET/POST/PUT/DELETE | /api/v1/employee-shifts | GenericCrudHandler<EmployeeShift> | employee_shift | â€” | Implemented |
| Clinical | Encounter | GET/POST/PUT/DELETE | /api/v1/encounters | GenericCrudHandler<Encounter> | encounter | â€” | Implemented |
| System | HospitalSite | GET/POST/PUT/DELETE | /api/v1/hospital-sites | GenericCrudHandler<HospitalSite> | hospital_site | â€” | Implemented |
| Radiology | ImagingOrder | GET/POST/PUT/DELETE | /api/v1/imaging-orders | GenericCrudHandler<ImagingOrder> | imaging_order | â€” | Implemented |
| Radiology | ImagingResult | GET/POST/PUT/DELETE | /api/v1/imaging-results | GenericCrudHandler<ImagingResult> | imaging_result | â€” | Implemented |
| Radiology | ImagingType | GET/POST/PUT/DELETE | /api/v1/imaging-types | GenericCrudHandler<ImagingType> | imaging_type | â€” | Implemented |
| Billing | InsuranceClaim | GET/POST/PUT/DELETE | /api/v1/insurance-claims | GenericCrudHandler<InsuranceClaim> | insurance_claim | â€” | Implemented |
| Billing | InsuranceClaimItem | GET/POST/PUT/DELETE | /api/v1/insurance-claim-items | GenericCrudHandler<InsuranceClaimItem> | insurance_claim_item | â€” | Implemented |
| Billing | InsuranceProvider | GET/POST/PUT/DELETE | /api/v1/insurance-providers | GenericCrudHandler<InsuranceProvider> | insurance_provider | â€” | Implemented |
| Inventory | InventoryTransaction | GET/POST/PUT/DELETE | /api/v1/inventory-transactions | GenericCrudHandler<InventoryTransaction> | inventory_transaction | â€” | Implemented |
| Billing | Invoice | GET/POST/PUT/DELETE | /api/v1/invoices | GenericCrudHandler<Invoice> | invoices | Existing stored workflow | Implemented |
| Billing | InvoiceItem | GET/POST/PUT/DELETE | /api/v1/invoice-items | GenericCrudHandler<InvoiceItem> | invoice_item | â€” | Implemented |
| Laboratory | LabOrder | GET/POST/PUT/DELETE | /api/v1/lab-orders | GenericCrudHandler<LabOrder> | lab_orders | â€” | Implemented |
| Laboratory | LabOrderItem | GET/POST/PUT/DELETE | /api/v1/lab-order-items | GenericCrudHandler<LabOrderItem> | lab_order_item | â€” | Implemented |
| Laboratory | LabReferenceRange | GET/POST/PUT/DELETE | /api/v1/lab-reference-ranges | GenericCrudHandler<LabReferenceRange> | lab_reference_range | â€” | Implemented |
| Laboratory | LabResult | GET/POST/PUT/DELETE | /api/v1/lab-results | GenericCrudHandler<LabResult> | lab_result | â€” | Implemented |
| Laboratory | LabSample | GET/POST/PUT/DELETE | /api/v1/lab-samples | GenericCrudHandler<LabSample> | lab_sample | â€” | Implemented |
| Laboratory | LabTest | GET/POST/PUT/DELETE | /api/v1/lab-tests | GenericCrudHandler<LabTest> | lab_test | â€” | Implemented |
| Clinical | MedicalRecord | GET/POST/PUT/DELETE | /api/v1/medical-records | GenericCrudHandler<MedicalRecord> | medical_record | â€” | Implemented |
| Clinical | MedicalSpecialty | GET/POST/PUT/DELETE | /api/v1/medical-specialties | GenericCrudHandler<MedicalSpecialty> | medical_specialty | â€” | Implemented |
| Inventory | MedicalSupply | GET/POST/PUT/DELETE | /api/v1/medical-supplies | GenericCrudHandler<MedicalSupply> | medical_supply | â€” | Implemented |
| Pharmacy | Medication | GET/POST/PUT/DELETE | /api/v1/medications | GenericCrudHandler<Medication> | medication | â€” | Implemented |
| Pharmacy | MedicationCategory | GET/POST/PUT/DELETE | /api/v1/medication-categories | GenericCrudHandler<MedicationCategory> | medication_category | â€” | Implemented |
| System | Notification | GET/POST/PUT/DELETE | /api/v1/notifications | GenericCrudHandler<Notification> | notification | â€” | Implemented |
| System | NotificationTemplate | GET/POST/PUT/DELETE | /api/v1/notification-templates | GenericCrudHandler<NotificationTemplate> | notification_template | â€” | Implemented |
| Employees | Nurse | GET/POST/PUT/DELETE | /api/v1/nurses | GenericCrudHandler<Nurse> | nurse | â€” | Implemented |
| Clinical | OperatingRoom | GET/POST/PUT/DELETE | /api/v1/operating-rooms | GenericCrudHandler<OperatingRoom> | operating_room | â€” | Implemented |
| Patients | Patient | GET/POST/PUT/DELETE | /api/v1/patients | GenericCrudHandler<Patient> | patients | Existing stored workflow | Implemented |
| Patients | PatientAddress | GET/POST/PUT/DELETE | /api/v1/patient-addresses | GenericCrudHandler<PatientAddress> | patient_address | â€” | Implemented |
| Patients | PatientAllergy | GET/POST/PUT/DELETE | /api/v1/patient-allergies | GenericCrudHandler<PatientAllergy> | patient_allergy | â€” | Implemented |
| Patients | PatientIdentifier | GET/POST/PUT/DELETE | /api/v1/patient-identifiers | GenericCrudHandler<PatientIdentifier> | patient_identifier | â€” | Implemented |
| Patients | PatientInsurance | GET/POST/PUT/DELETE | /api/v1/patient-insurances | GenericCrudHandler<PatientInsurance> | patient_insurance | â€” | Implemented |
| Patients | PatientMedicalHistory | GET/POST/PUT/DELETE | /api/v1/patient-medical-histories | GenericCrudHandler<PatientMedicalHistory> | patient_medical_history | â€” | Implemented |
| Billing | Payment | GET/POST/PUT/DELETE | /api/v1/payments | GenericCrudHandler<Payment> | payment | â€” | Implemented |
| Billing | PaymentMethod | GET/POST/PUT/DELETE | /api/v1/payment-methods | GenericCrudHandler<PaymentMethod> | payment_method | â€” | Implemented |
| Employees | Pharmacist | GET/POST/PUT/DELETE | /api/v1/pharmacists | GenericCrudHandler<Pharmacist> | pharmacist | â€” | Implemented |
| Pharmacy | PharmacyStockTransaction | GET/POST/PUT/DELETE | /api/v1/pharmacy-stock-transactions | GenericCrudHandler<PharmacyStockTransaction> | pharmacy_stock_transaction | â€” | Implemented |
| Pharmacy | Prescription | GET/POST/PUT/DELETE | /api/v1/prescriptions | GenericCrudHandler<Prescription> | prescriptions | Existing stored workflow | Implemented |
| Pharmacy | PrescriptionItem | GET/POST/PUT/DELETE | /api/v1/prescription-items | GenericCrudHandler<PrescriptionItem> | prescription_item | â€” | Implemented |
| Clinical | ProcedureCode | GET/POST/PUT/DELETE | /api/v1/procedure-codes | GenericCrudHandler<ProcedureCode> | procedure_code | â€” | Implemented |
| Inventory | PurchaseOrder | GET/POST/PUT/DELETE | /api/v1/purchase-orders | GenericCrudHandler<PurchaseOrder> | purchase_order | â€” | Implemented |
| Inventory | PurchaseOrderItem | GET/POST/PUT/DELETE | /api/v1/purchase-order-items | GenericCrudHandler<PurchaseOrderItem> | purchase_order_item | â€” | Implemented |
| Employees | Receptionist | GET/POST/PUT/DELETE | /api/v1/receptionists | GenericCrudHandler<Receptionist> | receptionist | â€” | Implemented |
| Clinical | Room | GET/POST/PUT/DELETE | /api/v1/rooms | GenericCrudHandler<Room> | room | â€” | Implemented |
| Appointments | ScheduleSlot | GET/POST/PUT/DELETE | /api/v1/schedule-slots | GenericCrudHandler<ScheduleSlot> | schedule_slot | â€” | Implemented |
| Billing | ServicePrice | GET/POST/PUT/DELETE | /api/v1/service-prices | GenericCrudHandler<ServicePrice> | service_price | â€” | Implemented |
| Employees | StaffDepartment | GET/POST/PUT/DELETE | /api/v1/staff-departments | GenericCrudHandler<StaffDepartment> | staff_department | â€” | Implemented |
| Inventory | Supplier | GET/POST/PUT/DELETE | /api/v1/suppliers | GenericCrudHandler<Supplier> | supplier | â€” | Implemented |
| Clinical | Surgery | GET/POST/PUT/DELETE | /api/v1/surgeries | GenericCrudHandler<Surgery> | surgery | â€” | Implemented |
| Appointments | SurgerySchedule | GET/POST/PUT/DELETE | /api/v1/surgery-schedules | GenericCrudHandler<SurgerySchedule> | surgery_schedule | â€” | Implemented |
| Clinical | SurgeryTeamMember | GET/POST/PUT/DELETE | /api/v1/surgery-team-members | GenericCrudHandler<SurgeryTeamMember> | surgery_team_member | â€” | Implemented |
| System | SystemSetting | GET/POST/PUT/DELETE | /api/v1/system-settings | GenericCrudHandler<SystemSetting> | system_setting | â€” | Implemented |
| Employees | Technician | GET/POST/PUT/DELETE | /api/v1/technicians | GenericCrudHandler<Technician> | technician | â€” | Implemented |
| Clinical | TreatmentPlan | GET/POST/PUT/DELETE | /api/v1/treatment-plans | GenericCrudHandler<TreatmentPlan> | treatment_plan | â€” | Implemented |
| Clinical | TreatmentPlanItem | GET/POST/PUT/DELETE | /api/v1/treatment-plan-items | GenericCrudHandler<TreatmentPlanItem> | treatment_plan_item | â€” | Implemented |
| Clinical | VitalSign | GET/POST/PUT/DELETE | /api/v1/vital-signs | GenericCrudHandler<VitalSign> | vital_sign | â€” | Implemented |
| Appointments | WaitingQueue | GET/POST/PUT/DELETE | /api/v1/waiting-queues | GenericCrudHandler<WaitingQueue> | waiting_queue | â€” | Implemented |
| Admissions | Ward | GET/POST/PUT/DELETE | /api/v1/wards | GenericCrudHandler<Ward> | ward | â€” | Implemented |
| Admissions | WardTransfer | GET/POST/PUT/DELETE | /api/v1/ward-transfers | GenericCrudHandler<WardTransfer> | ward_transfer | â€” | Implemented |
| Dashboard | Operational dashboard | GET | /api/v1/workflows/dashboard | StoredProcedureEndpoints | aggregate | sp_dashboard_statistics | Implemented |
| Identity | Users and roles | CRUD | Identity /api/v1/users, /roles | IdentityAdminController | AspNetUsers/AspNetRoles | â€” | Admin Portal only |
