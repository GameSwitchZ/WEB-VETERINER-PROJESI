using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VeterinerKlinikTakip.Migrations
{
    /// <inheritdoc />
    public partial class AddOwnerIdentityAndPetWeight : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "WeightKg",
                table: "Pets",
                type: "TEXT",
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "IdentityUserId",
                table: "Owners",
                type: "TEXT",
                nullable: false,
                defaultValue: "");

            migrationBuilder.CreateIndex(
                name: "IX_Owners_IdentityUserId",
                table: "Owners",
                column: "IdentityUserId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_Owners_AspNetUsers_IdentityUserId",
                table: "Owners",
                column: "IdentityUserId",
                principalTable: "AspNetUsers",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Owners_AspNetUsers_IdentityUserId",
                table: "Owners");

            migrationBuilder.DropIndex(
                name: "IX_Owners_IdentityUserId",
                table: "Owners");

            migrationBuilder.DropColumn(
                name: "WeightKg",
                table: "Pets");

            migrationBuilder.DropColumn(
                name: "IdentityUserId",
                table: "Owners");
        }
    }
}
