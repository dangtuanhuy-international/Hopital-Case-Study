using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Hospital.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class FixAppointmentConcurrency : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("""
DROP VIEW IF EXISTS appointment CASCADE;
ALTER TABLE appointments DROP COLUMN version;
ALTER TABLE appointments ADD COLUMN version bigint NOT NULL DEFAULT 1;
CREATE VIEW appointment AS SELECT * FROM appointments;
CREATE OR REPLACE FUNCTION sp_appointment_search(p_doctor_id uuid DEFAULT NULL,p_from timestamptz DEFAULT '-infinity',p_to timestamptz DEFAULT 'infinity') RETURNS SETOF appointment LANGUAGE sql STABLE AS $$ SELECT * FROM appointment WHERE (p_doctor_id IS NULL OR doctor_id=p_doctor_id) AND starts_at>=p_from AND starts_at<p_to ORDER BY starts_at $$;
CREATE OR REPLACE FUNCTION sp_appointment_create(p_patient_id uuid,p_doctor_id uuid,p_starts_at timestamptz,p_ends_at timestamptz,p_reason text) RETURNS SETOF appointment LANGUAGE plpgsql AS $$ DECLARE v_id uuid:=gen_random_uuid(); BEGIN IF p_ends_at<=p_starts_at THEN RAISE EXCEPTION 'Invalid appointment interval'; END IF; IF EXISTS(SELECT 1 FROM appointment WHERE doctor_id=p_doctor_id AND status<>4 AND starts_at<p_ends_at AND ends_at>p_starts_at) THEN RAISE EXCEPTION 'Doctor schedule conflict'; END IF; INSERT INTO appointment(id,patient_id,doctor_id,starts_at,ends_at,status,reason,created_at) VALUES(v_id,p_patient_id,p_doctor_id,p_starts_at,p_ends_at,0,p_reason,now()); RETURN QUERY SELECT * FROM appointment WHERE id=v_id; END $$;
""");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql("ALTER TABLE appointments DROP COLUMN version; ALTER TABLE appointments ADD COLUMN version xid;");
        }
    }
}
