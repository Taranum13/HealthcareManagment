using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HealthcareManagment.Migrations
{
    /// <inheritdoc />
    public partial class pd1 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Patients",
                newName: "PatientName");

            migrationBuilder.RenameColumn(
                name: "Specialization",
                table: "Doctors",
                newName: "Speciality");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Doctors",
                newName: "DoctorName");

            migrationBuilder.AddColumn<int>(
                name: "Capacity",
                table: "Rooms",
                type: "int",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<string>(
                name: "Gender",
                table: "Patients",
                type: "nvarchar(max)",
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Capacity",
                table: "Rooms");

            migrationBuilder.DropColumn(
                name: "Gender",
                table: "Patients");

            migrationBuilder.RenameColumn(
                name: "PatientName",
                table: "Patients",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "Speciality",
                table: "Doctors",
                newName: "Specialization");

            migrationBuilder.RenameColumn(
                name: "DoctorName",
                table: "Doctors",
                newName: "Name");
        }
    }
}
