using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VeterinerKlinikTakip.Migrations
{
    /// <inheritdoc />
    public partial class AddVeterinarianWorkingHours : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "EndTime",
                table: "Veterinarians",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "StartTime",
                table: "Veterinarians",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "WorkingDays",
                table: "Veterinarians",
                type: "TEXT",
                maxLength: 30,
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "EndTime",
                table: "Veterinarians");

            migrationBuilder.DropColumn(
                name: "StartTime",
                table: "Veterinarians");

            migrationBuilder.DropColumn(
                name: "WorkingDays",
                table: "Veterinarians");
        }
    }
}
