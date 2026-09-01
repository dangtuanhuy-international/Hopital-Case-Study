# Seed Coverage

Generated from the live local PostgreSQL development database after the metadata-driven seeder completed.

The application startup verifier dynamically enumerates every public business table and fails startup when any non-excluded table is empty. Current result: **81/81 business tables populated; 0 empty**.

| Table | Seed Rows | Seed Strategy |
|---|---:|---|
| admissions | 1 | Deterministic interconnected development seed |
| appointment_status_history | 1 | Deterministic interconnected development seed |
| appointment_type | 1 | Deterministic interconnected development seed |
| appointments | 3 | Deterministic interconnected development seed |
| audit_log | 1 | Deterministic interconnected development seed |
| bed | 3 | Deterministic interconnected development seed |
| bed_assignment | 1 | Deterministic interconnected development seed |
| branch | 3 | Deterministic interconnected development seed |
| clinical_note | 1 | Deterministic interconnected development seed |
| clinical_procedure | 1 | Deterministic interconnected development seed |
| department | 3 | Deterministic interconnected development seed |
| diagnosis | 1 | Deterministic interconnected development seed |
| diagnosis_code | 1 | Deterministic interconnected development seed |
| discharge | 1 | Deterministic interconnected development seed |
| doctor_schedule | 1 | Deterministic interconnected development seed |
| doctors | 3 | Deterministic interconnected development seed |
| drug_interaction | 1 | Deterministic interconnected development seed |
| drug_inventories | 3 | Deterministic interconnected development seed |
| drug_manufacturer | 1 | Deterministic interconnected development seed |
| emergency_contact | 1 | Deterministic interconnected development seed |
| employee | 2 | Deterministic interconnected development seed |
| employee_address | 1 | Deterministic interconnected development seed |
| employee_shift | 1 | Deterministic interconnected development seed |
| encounter | 1 | Deterministic interconnected development seed |
| hospital_site | 3 | Deterministic interconnected development seed |
| imaging_order | 1 | Deterministic interconnected development seed |
| imaging_result | 1 | Deterministic interconnected development seed |
| imaging_type | 1 | Deterministic interconnected development seed |
| insurance_claim | 1 | Deterministic interconnected development seed |
| insurance_claim_item | 1 | Deterministic interconnected development seed |
| insurance_provider | 2 | Deterministic interconnected development seed |
| inventory_transaction | 1 | Deterministic interconnected development seed |
| invoice_item | 2 | Deterministic interconnected development seed |
| invoices | 2 | Deterministic interconnected development seed |
| lab_order_item | 1 | Deterministic interconnected development seed |
| lab_orders | 1 | Deterministic interconnected development seed |
| lab_reference_range | 1 | Deterministic interconnected development seed |
| lab_result | 1 | Deterministic interconnected development seed |
| lab_sample | 1 | Deterministic interconnected development seed |
| lab_test | 3 | Deterministic interconnected development seed |
| medical_record | 1 | Deterministic interconnected development seed |
| medical_specialty | 1 | Deterministic interconnected development seed |
| medical_supply | 3 | Deterministic interconnected development seed |
| medication | 3 | Deterministic interconnected development seed |
| medication_category | 3 | Deterministic interconnected development seed |
| notification | 1 | Deterministic interconnected development seed |
| notification_template | 1 | Deterministic interconnected development seed |
| nurse | 2 | Deterministic interconnected development seed |
| operating_room | 1 | Deterministic interconnected development seed |
| patient_address | 1 | Deterministic interconnected development seed |
| patient_allergy | 1 | Deterministic interconnected development seed |
| patient_identifier | 1 | Deterministic interconnected development seed |
| patient_insurance | 1 | Deterministic interconnected development seed |
| patient_medical_history | 1 | Deterministic interconnected development seed |
| patients | 3 | Deterministic interconnected development seed |
| payment | 1 | Deterministic interconnected development seed |
| payment_method | 2 | Deterministic interconnected development seed |
| pharmacist | 1 | Deterministic interconnected development seed |
| pharmacy_stock_transaction | 1 | Deterministic interconnected development seed |
| prescription_item | 2 | Deterministic interconnected development seed |
| prescriptions | 2 | Deterministic interconnected development seed |
| procedure_code | 1 | Deterministic interconnected development seed |
| purchase_order | 1 | Deterministic interconnected development seed |
| purchase_order_item | 1 | Deterministic interconnected development seed |
| receptionist | 1 | Deterministic interconnected development seed |
| room | 2 | Deterministic interconnected development seed |
| schedule_slot | 1 | Deterministic interconnected development seed |
| service_price | 1 | Deterministic interconnected development seed |
| staff_department | 1 | Deterministic interconnected development seed |
| supplier | 2 | Deterministic interconnected development seed |
| surgery | 1 | Deterministic interconnected development seed |
| surgery_schedule | 1 | Deterministic interconnected development seed |
| surgery_team_member | 1 | Deterministic interconnected development seed |
| system_setting | 1 | Deterministic interconnected development seed |
| technician | 1 | Deterministic interconnected development seed |
| treatment_plan | 1 | Deterministic interconnected development seed |
| treatment_plan_item | 1 | Deterministic interconnected development seed |
| vital_sign | 1 | Deterministic interconnected development seed |
| waiting_queue | 1 | Deterministic interconnected development seed |
| ward | 3 | Deterministic interconnected development seed |
| ward_transfer | 1 | Deterministic interconnected development seed |

TOTAL BUSINESS TABLES: 81  
TABLES WITH DATA: 81  
EMPTY BUSINESS TABLES: 0

## Identity coverage

Identity startup independently verifies that `AspNetUsers`, `AspNetRoles`, `AspNetUserRoles`, `AspNetUserClaims`, `AspNetRoleClaims`, `OpenIddictApplications`, and `OpenIddictScopes` are populated. The following security-state tables are intentionally not pre-seeded: `AspNetUserLogins` (external providers), `AspNetUserTokens` (reset/2FA flows), `OpenIddictAuthorizations` (interactive grants), and `OpenIddictTokens` (live grants). Token rows are created naturally during end-to-end authentication tests.
