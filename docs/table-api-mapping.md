# Table-to-API Mapping

All business entities are registered through `ResourceRegistry` and handled through MediatR generic CQRS. Specialized workflow routes remain under `/api/v1/workflows/*`.

Stored-routine workflow routes cover patient search, appointment search, available beds, admission creation, prescription creation, invoice search, inventory adjustment, and dashboard statistics. The dedicated routes are under `/api/v1/workflows/stored/*`; inventory and dashboard retain their existing `/api/v1/workflows/*` endpoints.

| Table | Entity | REST Route | GET | GET by ID | HEAD | POST | PUT | DELETE | OPTIONS | CQRS | SP-backed |
|---|---|---|---|---|---|---|---|---|---|---|---|
| admissions | Admission | /api/v1/admissions | YES | YES | YES | YES | YES | YES | YES | YES | YES |
| appointments | Appointment | /api/v1/appointments | YES | YES | YES | YES | YES | YES | YES | YES | YES |
| appointment_status_history | AppointmentStatusHistory | /api/v1/appointment-status-histories | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| appointment_type | AppointmentType | /api/v1/appointment-types | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| audit_log | AuditLog | /api/v1/audit-logs | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| bed | Bed | /api/v1/beds | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| bed_assignment | BedAssignment | /api/v1/bed-assignments | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| branch | Branch | /api/v1/branchs | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| clinical_note | ClinicalNote | /api/v1/clinical-notes | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| clinical_procedure | ClinicalProcedure | /api/v1/clinical-procedures | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| department | Department | /api/v1/departments | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| diagnosis | Diagnosis | /api/v1/diagnosises | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| diagnosis_code | DiagnosisCode | /api/v1/diagnosis-codes | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| discharge | Discharge | /api/v1/discharges | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| doctors | Doctor | /api/v1/doctors | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| doctor_schedule | DoctorSchedule | /api/v1/doctor-schedules | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| drug_interaction | DrugInteraction | /api/v1/drug-interactions | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| drug_inventories | DrugInventory | /api/v1/drug-inventories | YES | YES | YES | YES | YES | YES | YES | YES | YES |
| drug_manufacturer | DrugManufacturer | /api/v1/drug-manufacturers | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| emergency_contact | EmergencyContact | /api/v1/emergency-contacts | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| employee | Employee | /api/v1/employees | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| employee_address | EmployeeAddress | /api/v1/employee-addresses | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| employee_shift | EmployeeShift | /api/v1/employee-shifts | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| encounter | Encounter | /api/v1/encounters | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| hospital_site | HospitalSite | /api/v1/hospital-sites | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| imaging_order | ImagingOrder | /api/v1/imaging-orders | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| imaging_result | ImagingResult | /api/v1/imaging-results | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| imaging_type | ImagingType | /api/v1/imaging-types | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| insurance_claim | InsuranceClaim | /api/v1/insurance-claims | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| insurance_claim_item | InsuranceClaimItem | /api/v1/insurance-claim-items | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| insurance_provider | InsuranceProvider | /api/v1/insurance-providers | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| inventory_transaction | InventoryTransaction | /api/v1/inventory-transactions | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| invoices | Invoice | /api/v1/invoices | YES | YES | YES | YES | YES | YES | YES | YES | YES |
| invoice_item | InvoiceItem | /api/v1/invoice-items | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| lab_orders | LabOrder | /api/v1/lab-orders | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| lab_order_item | LabOrderItem | /api/v1/lab-order-items | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| lab_reference_range | LabReferenceRange | /api/v1/lab-reference-ranges | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| lab_result | LabResult | /api/v1/lab-results | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| lab_sample | LabSample | /api/v1/lab-samples | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| lab_test | LabTest | /api/v1/lab-tests | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| medical_record | MedicalRecord | /api/v1/medical-records | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| medical_specialty | MedicalSpecialty | /api/v1/medical-specialties | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| medical_supply | MedicalSupply | /api/v1/medical-supplies | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| medication | Medication | /api/v1/medications | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| medication_category | MedicationCategory | /api/v1/medication-categories | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| notification | Notification | /api/v1/notifications | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| notification_template | NotificationTemplate | /api/v1/notification-templates | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| nurse | Nurse | /api/v1/nurses | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| operating_room | OperatingRoom | /api/v1/operating-rooms | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| patients | Patient | /api/v1/patients | YES | YES | YES | YES | YES | YES | YES | YES | YES |
| patient_address | PatientAddress | /api/v1/patient-addresses | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| patient_allergy | PatientAllergy | /api/v1/patient-allergies | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| patient_identifier | PatientIdentifier | /api/v1/patient-identifiers | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| patient_insurance | PatientInsurance | /api/v1/patient-insurances | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| patient_medical_history | PatientMedicalHistory | /api/v1/patient-medical-histories | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| payment | Payment | /api/v1/payments | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| payment_method | PaymentMethod | /api/v1/payment-methods | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| pharmacist | Pharmacist | /api/v1/pharmacists | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| pharmacy_stock_transaction | PharmacyStockTransaction | /api/v1/pharmacy-stock-transactions | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| prescriptions | Prescription | /api/v1/prescriptions | YES | YES | YES | YES | YES | YES | YES | YES | YES |
| prescription_item | PrescriptionItem | /api/v1/prescription-items | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| procedure_code | ProcedureCode | /api/v1/procedure-codes | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| purchase_order | PurchaseOrder | /api/v1/purchase-orders | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| purchase_order_item | PurchaseOrderItem | /api/v1/purchase-order-items | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| receptionist | Receptionist | /api/v1/receptionists | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| room | Room | /api/v1/rooms | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| schedule_slot | ScheduleSlot | /api/v1/schedule-slots | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| service_price | ServicePrice | /api/v1/service-prices | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| staff_department | StaffDepartment | /api/v1/staff-departments | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| supplier | Supplier | /api/v1/suppliers | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| surgery | Surgery | /api/v1/surgeries | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| surgery_schedule | SurgerySchedule | /api/v1/surgery-schedules | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| surgery_team_member | SurgeryTeamMember | /api/v1/surgery-team-members | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| system_setting | SystemSetting | /api/v1/system-settings | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| technician | Technician | /api/v1/technicians | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| treatment_plan | TreatmentPlan | /api/v1/treatment-plans | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| treatment_plan_item | TreatmentPlanItem | /api/v1/treatment-plan-items | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| vital_sign | VitalSign | /api/v1/vital-signs | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| waiting_queue | WaitingQueue | /api/v1/waiting-queues | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| ward | Ward | /api/v1/wards | YES | YES | YES | YES | YES | YES | YES | YES | NO |
| ward_transfer | WardTransfer | /api/v1/ward-transfers | YES | YES | YES | YES | YES | YES | YES | YES | NO |

Business tables: 81  
REST resources: 81  
REST coverage: 100% (verified by `RestCoverageTests` against OpenAPI).
