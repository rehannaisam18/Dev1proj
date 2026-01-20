using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Dev1proj.Migrations
{
    /// <inheritdoc />
    public partial class added4 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Department",
                table: "EmployeeProfiles",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "Designation",
                table: "EmployeeProfiles",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Department",
                table: "EmployeeProfiles");

            migrationBuilder.DropColumn(
                name: "Designation",
                table: "EmployeeProfiles");
        }
    }
}
