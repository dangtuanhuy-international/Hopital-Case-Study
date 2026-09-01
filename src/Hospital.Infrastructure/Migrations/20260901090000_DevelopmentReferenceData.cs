using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
namespace Hospital.Infrastructure.Migrations;

[DbContext(typeof(HospitalDbContext))]
[Migration("20260901090000_DevelopmentReferenceData")]
public sealed class DevelopmentReferenceData : Migration
{
    protected override void Up(MigrationBuilder m) => m.Sql("""
INSERT INTO hospital_site(id,name,code,created_at) VALUES('10000000-0000-0000-0000-000000000001','Central General Hospital','CGH',now()) ON CONFLICT DO NOTHING;
INSERT INTO branch(id,hospital_site_id,name,created_at) VALUES('10000000-0000-0000-0000-000000000002','10000000-0000-0000-0000-000000000001','Main Campus',now()) ON CONFLICT DO NOTHING;
INSERT INTO department(id,branch_id,name,created_at) VALUES('10000000-0000-0000-0000-000000000003','10000000-0000-0000-0000-000000000002','Internal Medicine',now()) ON CONFLICT DO NOTHING;
INSERT INTO doctors(id,employee_number,first_name,last_name,department_id,license_number,is_active,created_at) VALUES('10000000-0000-0000-0000-000000000004','DOC-SEED','Gregory','House','10000000-0000-0000-0000-000000000003','MD-SEED',true,now()) ON CONFLICT DO NOTHING;
INSERT INTO patients(id,medical_record_number,first_name,last_name,date_of_birth,gender,email,phone,is_active,created_at) VALUES('10000000-0000-0000-0000-000000000005','MRN-SEED-001','Ada','Lovelace','1985-12-10',1,'ada.seed@example.test','+15550101',true,now()) ON CONFLICT DO NOTHING;
INSERT INTO ward(id,department_id,name,created_at) VALUES('10000000-0000-0000-0000-000000000006','10000000-0000-0000-0000-000000000003','Ward A',now()) ON CONFLICT DO NOTHING;
INSERT INTO room(id,department_id,number,created_at) VALUES('10000000-0000-0000-0000-000000000007','10000000-0000-0000-0000-000000000003','101',now()) ON CONFLICT DO NOTHING;
INSERT INTO bed(id,ward_id,number,is_occupied,created_at) VALUES('10000000-0000-0000-0000-000000000008','10000000-0000-0000-0000-000000000006','A-01',false,now()) ON CONFLICT DO NOTHING;
INSERT INTO medication_category(id,name,created_at) VALUES('10000000-0000-0000-0000-000000000009','Analgesics',now()) ON CONFLICT DO NOTHING;
INSERT INTO medication(id,code,name,medication_category_id,unit_price,created_at) VALUES('10000000-0000-0000-0000-000000000010','MED-SEED','Paracetamol 500mg','10000000-0000-0000-0000-000000000009',0.25,now()) ON CONFLICT DO NOTHING;
INSERT INTO drug_inventories(id,medication_id,branch_id,quantity_on_hand,reorder_level,created_at) VALUES('10000000-0000-0000-0000-000000000011','10000000-0000-0000-0000-000000000010','10000000-0000-0000-0000-000000000002',500,100,now()) ON CONFLICT DO NOTHING;
INSERT INTO appointments(id,patient_id,doctor_id,starts_at,ends_at,status,reason,created_at) VALUES('10000000-0000-0000-0000-000000000012','10000000-0000-0000-0000-000000000005','10000000-0000-0000-0000-000000000004',now()+interval '1 day',now()+interval '1 day 30 minutes',0,'Annual checkup',now()) ON CONFLICT DO NOTHING;
INSERT INTO prescriptions(id,patient_id,doctor_id,prescribed_at,status,created_at) VALUES('10000000-0000-0000-0000-000000000013','10000000-0000-0000-0000-000000000005','10000000-0000-0000-0000-000000000004',now(),'Active',now()) ON CONFLICT DO NOTHING;
INSERT INTO prescription_item(id,prescription_id,medication_id,dosage,frequency,duration_days,created_at) VALUES('10000000-0000-0000-0000-000000000014','10000000-0000-0000-0000-000000000013','10000000-0000-0000-0000-000000000010','500mg','Twice daily',5,now()) ON CONFLICT DO NOTHING;
INSERT INTO lab_test(id,code,name,created_at) VALUES('10000000-0000-0000-0000-000000000015','CBC-SEED','Complete Blood Count',now()) ON CONFLICT DO NOTHING;
INSERT INTO invoices(id,invoice_number,patient_id,total,paid_amount,status,created_at) VALUES('10000000-0000-0000-0000-000000000016','INV-SEED-001','10000000-0000-0000-0000-000000000005',100,0,1,now()) ON CONFLICT DO NOTHING;
INSERT INTO invoice_item(id,invoice_id,description,quantity,unit_price,created_at) VALUES('10000000-0000-0000-0000-000000000017','10000000-0000-0000-0000-000000000016','Consultation',1,100,now()) ON CONFLICT DO NOTHING;
INSERT INTO medical_supply(id,code,name,created_at) VALUES('10000000-0000-0000-0000-000000000018','SUP-SEED','Examination gloves',now()) ON CONFLICT DO NOTHING;
""");
    protected override void Down(MigrationBuilder m) => m.Sql("DELETE FROM medical_supply WHERE id='10000000-0000-0000-0000-000000000018';DELETE FROM invoice_item WHERE id='10000000-0000-0000-0000-000000000017';DELETE FROM invoices WHERE id='10000000-0000-0000-0000-000000000016';DELETE FROM lab_test WHERE id='10000000-0000-0000-0000-000000000015';DELETE FROM prescription_item WHERE id='10000000-0000-0000-0000-000000000014';DELETE FROM prescriptions WHERE id='10000000-0000-0000-0000-000000000013';");
}
