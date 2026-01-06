using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace ProiectArcade_LazarDaria_MagureanPatricia.Migrations
{
    /// <inheritdoc />
    public partial class AddUserEmailToReservation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "UserEmail",
                table: "Reservation",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "UserEmail",
                table: "Reservation");
        }
    }
}
