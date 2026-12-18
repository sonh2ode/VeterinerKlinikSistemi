using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VeterinerKlinikSistemi.Data.Migrations
{
    /// <inheritdoc />
    public partial class RandevuDurumVeMuayeneNotu : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "Durum",
                table: "Randevular",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "");

            migrationBuilder.AddColumn<string>(
                name: "MuayeneNotu",
                table: "Randevular",
                type: "nvarchar(500)",
                maxLength: 500,
                nullable: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "Durum",
                table: "Randevular");

            migrationBuilder.DropColumn(
                name: "MuayeneNotu",
                table: "Randevular");
        }
    }
}
