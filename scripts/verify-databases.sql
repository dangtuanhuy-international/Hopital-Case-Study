\pset pager off
SELECT datname FROM pg_database WHERE datname IN ('hospital_db','hospital_identity_db') ORDER BY datname;
\connect hospital_db
SELECT * FROM "__EFMigrationsHistory" ORDER BY "MigrationId";
SELECT count(*) AS hospital_table_count FROM information_schema.tables WHERE table_schema='public' AND table_type='BASE TABLE';
SELECT routine_schema,routine_name,routine_type FROM information_schema.routines WHERE routine_schema='public' AND routine_name LIKE 'sp_%' ORDER BY routine_name;
SELECT (SELECT count(*) FROM hospital_site) hospitals,(SELECT count(*) FROM department) departments,(SELECT count(*) FROM doctors) doctors,(SELECT count(*) FROM patients) patients,(SELECT count(*) FROM room) rooms,(SELECT count(*) FROM bed) beds,(SELECT count(*) FROM appointments) appointments,(SELECT count(*) FROM medication) medications,(SELECT count(*) FROM prescriptions) prescriptions,(SELECT count(*) FROM lab_test) lab_tests,(SELECT count(*) FROM invoices) invoices,(SELECT count(*) FROM drug_inventories) inventory,(SELECT count(*) FROM medical_supply) supplies;
\connect hospital_identity_db
SELECT * FROM "__EFMigrationsHistory" ORDER BY "MigrationId";
SELECT count(*) AS identity_table_count FROM information_schema.tables WHERE table_schema='public' AND table_type='BASE TABLE';
SELECT (SELECT count(*) FROM "AspNetUsers") users,(SELECT count(*) FROM "AspNetRoles") roles,(SELECT count(*) FROM "OpenIddictApplications") clients,(SELECT count(*) FROM "AspNetUsers" WHERE "NormalizedEmail"='ADMIN@HOSPITAL.LOCAL') admin_users;
SELECT u."Email",r."Name" role FROM "AspNetUsers" u JOIN "AspNetUserRoles" ur ON ur."UserId"=u."Id" JOIN "AspNetRoles" r ON r."Id"=ur."RoleId" WHERE u."NormalizedEmail"='ADMIN@HOSPITAL.LOCAL';
