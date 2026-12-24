using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UniCore.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class ExpandStudentMasterRecord : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "academic_session",
                table: "students",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "admission_date",
                table: "students",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "admission_number",
                table: "students",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "admission_type",
                table: "students",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "alternative_phone",
                table: "students",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "bangla_name",
                table: "students",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "batch",
                table: "students",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "blood_group",
                table: "students",
                type: "character varying(10)",
                maxLength: 10,
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "created_at_utc",
                table: "students",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.AddColumn<DateOnly>(
                name: "date_of_birth",
                table: "students",
                type: "date",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "department",
                table: "students",
                type: "character varying(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "faculty",
                table: "students",
                type: "character varying(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "father_name",
                table: "students",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "father_occupation",
                table: "students",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "father_phone",
                table: "students",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "gender",
                table: "students",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "guardian_address",
                table: "students",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "guardian_name",
                table: "students",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "guardian_phone",
                table: "students",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "guardian_relationship",
                table: "students",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "institutional_email",
                table: "students",
                type: "character varying(254)",
                maxLength: 254,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "mother_name",
                table: "students",
                type: "character varying(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "mother_occupation",
                table: "students",
                type: "character varying(100)",
                maxLength: 100,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "mother_phone",
                table: "students",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "nationality",
                table: "students",
                type: "character varying(80)",
                maxLength: 80,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "permanent_address",
                table: "students",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "personal_email",
                table: "students",
                type: "character varying(254)",
                maxLength: 254,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "phone",
                table: "students",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "present_address",
                table: "students",
                type: "character varying(500)",
                maxLength: 500,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "program",
                table: "students",
                type: "character varying(150)",
                maxLength: 150,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "registration_number",
                table: "students",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "remarks",
                table: "students",
                type: "character varying(1000)",
                maxLength: 1000,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "roll_number",
                table: "students",
                type: "character varying(50)",
                maxLength: 50,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "section",
                table: "students",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "semester",
                table: "students",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "status",
                table: "students",
                type: "character varying(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "Active");

            migrationBuilder.AddColumn<string>(
                name: "study_shift",
                table: "students",
                type: "character varying(30)",
                maxLength: 30,
                nullable: true);

            migrationBuilder.AddColumn<DateTimeOffset>(
                name: "updated_at_utc",
                table: "students",
                type: "timestamp with time zone",
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_students_status",
                table: "students",
                column: "status");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_students_status",
                table: "students");

            migrationBuilder.DropColumn(
                name: "academic_session",
                table: "students");

            migrationBuilder.DropColumn(
                name: "admission_date",
                table: "students");

            migrationBuilder.DropColumn(
                name: "admission_number",
                table: "students");

            migrationBuilder.DropColumn(
                name: "admission_type",
                table: "students");

            migrationBuilder.DropColumn(
                name: "alternative_phone",
                table: "students");

            migrationBuilder.DropColumn(
                name: "bangla_name",
                table: "students");

            migrationBuilder.DropColumn(
                name: "batch",
                table: "students");

            migrationBuilder.DropColumn(
                name: "blood_group",
                table: "students");

            migrationBuilder.DropColumn(
                name: "created_at_utc",
                table: "students");

            migrationBuilder.DropColumn(
                name: "date_of_birth",
                table: "students");

            migrationBuilder.DropColumn(
                name: "department",
                table: "students");

            migrationBuilder.DropColumn(
                name: "faculty",
                table: "students");

            migrationBuilder.DropColumn(
                name: "father_name",
                table: "students");

            migrationBuilder.DropColumn(
                name: "father_occupation",
                table: "students");

            migrationBuilder.DropColumn(
                name: "father_phone",
                table: "students");

            migrationBuilder.DropColumn(
                name: "gender",
                table: "students");

            migrationBuilder.DropColumn(
                name: "guardian_address",
                table: "students");

            migrationBuilder.DropColumn(
                name: "guardian_name",
                table: "students");

            migrationBuilder.DropColumn(
                name: "guardian_phone",
                table: "students");

            migrationBuilder.DropColumn(
                name: "guardian_relationship",
                table: "students");

            migrationBuilder.DropColumn(
                name: "institutional_email",
                table: "students");

            migrationBuilder.DropColumn(
                name: "mother_name",
                table: "students");

            migrationBuilder.DropColumn(
                name: "mother_occupation",
                table: "students");

            migrationBuilder.DropColumn(
                name: "mother_phone",
                table: "students");

            migrationBuilder.DropColumn(
                name: "nationality",
                table: "students");

            migrationBuilder.DropColumn(
                name: "permanent_address",
                table: "students");

            migrationBuilder.DropColumn(
                name: "personal_email",
                table: "students");

            migrationBuilder.DropColumn(
                name: "phone",
                table: "students");

            migrationBuilder.DropColumn(
                name: "present_address",
                table: "students");

            migrationBuilder.DropColumn(
                name: "program",
                table: "students");

            migrationBuilder.DropColumn(
                name: "registration_number",
                table: "students");

            migrationBuilder.DropColumn(
                name: "remarks",
                table: "students");

            migrationBuilder.DropColumn(
                name: "roll_number",
                table: "students");

            migrationBuilder.DropColumn(
                name: "section",
                table: "students");

            migrationBuilder.DropColumn(
                name: "semester",
                table: "students");

            migrationBuilder.DropColumn(
                name: "status",
                table: "students");

            migrationBuilder.DropColumn(
                name: "study_shift",
                table: "students");

            migrationBuilder.DropColumn(
                name: "updated_at_utc",
                table: "students");
        }
    }
}
