using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace EF_Core_Homework_2.Migrations
{
    /// <inheritdoc />
    public partial class First_Migration : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Departments",
                columns: table => new
                {
                    departments_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    departments_financing = table.Column<decimal>(type: "money", nullable: true, defaultValue: 0m),
                    departments_name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__DepartmentId", x => x.departments_id);
                    table.CheckConstraint("CC__DepartmentFinancing", "[departments_financing] > 0");
                });

            migrationBuilder.CreateTable(
                name: "Faculties",
                columns: table => new
                {
                    faculties_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    faculties_name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__FacultieId", x => x.faculties_id);
                });

            migrationBuilder.CreateTable(
                name: "Groups",
                columns: table => new
                {
                    groups_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    groups_name = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    groups_rating = table.Column<int>(type: "int", nullable: true),
                    groups_year = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__GroupsId", x => x.groups_id);
                    table.CheckConstraint("CC__GroupRating", "[groups_rating] > 0 AND [groups_rating] <= 5");
                    table.CheckConstraint("CC__GroupYear", "[groups_year] >= 1 AND [groups_year] <= 5");
                });

            migrationBuilder.CreateTable(
                name: "Teachers",
                columns: table => new
                {
                    teachers_id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    teachers_employmentDate = table.Column<DateOnly>(type: "date", nullable: true),
                    teachers_name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    teachers_premium = table.Column<decimal>(type: "money", nullable: true, defaultValue: 0m),
                    teachers_salary = table.Column<decimal>(type: "money", nullable: true),
                    teachers_surname = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK__TeachersId", x => x.teachers_id);
                    table.CheckConstraint("CC__TeacherEmploymentDate", "[teachers_employmentDate] > '1990-01-01'");
                    table.CheckConstraint("CC__TeacherPremium", "[teachers_premium] > 0");
                    table.CheckConstraint("CC__TeacherSalary", "[teachers_salary] > 0");
                });

            migrationBuilder.CreateIndex(
                name: "UQ__DepartmeName",
                table: "Departments",
                column: "departments_name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ__FacultieName",
                table: "Faculties",
                column: "faculties_name",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "UQ__GroupsName",
                table: "Groups",
                column: "groups_name",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Departments");

            migrationBuilder.DropTable(
                name: "Faculties");

            migrationBuilder.DropTable(
                name: "Groups");

            migrationBuilder.DropTable(
                name: "Teachers");
        }
    }
}
