using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace UniCore.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class AddAcademicManagement : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "academic_faculties",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_academic_faculties", x => x.id);
                });

            migrationBuilder.CreateTable(
                name: "academic_departments",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    parent_id = table.Column<Guid>(type: "uuid", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_academic_departments", x => x.id);
                    table.ForeignKey(
                        name: "FK_academic_departments_academic_faculties_parent_id",
                        column: x => x.parent_id,
                        principalTable: "academic_faculties",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "academic_programs",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    parent_id = table.Column<Guid>(type: "uuid", nullable: false),
                    duration_years = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_academic_programs", x => x.id);
                    table.ForeignKey(
                        name: "FK_academic_programs_academic_departments_parent_id",
                        column: x => x.parent_id,
                        principalTable: "academic_departments",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "academic_semesters",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    parent_id = table.Column<Guid>(type: "uuid", nullable: false),
                    semester_number = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_academic_semesters", x => x.id);
                    table.ForeignKey(
                        name: "FK_academic_semesters_academic_programs_parent_id",
                        column: x => x.parent_id,
                        principalTable: "academic_programs",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "academic_courses",
                columns: table => new
                {
                    id = table.Column<Guid>(type: "uuid", nullable: false),
                    code = table.Column<string>(type: "character varying(30)", maxLength: 30, nullable: false),
                    name = table.Column<string>(type: "character varying(150)", maxLength: 150, nullable: false),
                    description = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: true),
                    is_active = table.Column<bool>(type: "boolean", nullable: false),
                    parent_id = table.Column<Guid>(type: "uuid", nullable: false),
                    credits = table.Column<decimal>(type: "numeric(4,2)", precision: 4, scale: 2, nullable: false),
                    course_type = table.Column<string>(type: "character varying(12)", maxLength: 12, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_academic_courses", x => x.id);
                    table.ForeignKey(
                        name: "FK_academic_courses_academic_semesters_parent_id",
                        column: x => x.parent_id,
                        principalTable: "academic_semesters",
                        principalColumn: "id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_academic_courses_code",
                table: "academic_courses",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_academic_courses_parent_id",
                table: "academic_courses",
                column: "parent_id");

            migrationBuilder.CreateIndex(
                name: "IX_academic_departments_code",
                table: "academic_departments",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_academic_departments_parent_id",
                table: "academic_departments",
                column: "parent_id");

            migrationBuilder.CreateIndex(
                name: "IX_academic_faculties_code",
                table: "academic_faculties",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_academic_programs_code",
                table: "academic_programs",
                column: "code",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_academic_programs_parent_id",
                table: "academic_programs",
                column: "parent_id");

            migrationBuilder.CreateIndex(
                name: "IX_academic_semesters_parent_id_code",
                table: "academic_semesters",
                columns: new[] { "parent_id", "code" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_academic_semesters_parent_id_semester_number",
                table: "academic_semesters",
                columns: new[] { "parent_id", "semester_number" },
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "academic_courses");

            migrationBuilder.DropTable(
                name: "academic_semesters");

            migrationBuilder.DropTable(
                name: "academic_programs");

            migrationBuilder.DropTable(
                name: "academic_departments");

            migrationBuilder.DropTable(
                name: "academic_faculties");
        }
    }
}
