using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hastaKayit2026.Migrations
{
    /// <inheritdoc />
    public partial class CiftCihazIkinciStok : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<long>(
                name: "IkinciStokId",
                table: "Satislar",
                type: "bigint",
                nullable: true);

            migrationBuilder.UpdateData(
                table: "Satislar",
                keyColumn: "SatisId",
                keyValue: 1L,
                column: "IkinciStokId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Satislar",
                keyColumn: "SatisId",
                keyValue: 2L,
                column: "IkinciStokId",
                value: null);

            migrationBuilder.UpdateData(
                table: "Satislar",
                keyColumn: "SatisId",
                keyValue: 3L,
                column: "IkinciStokId",
                value: null);

            migrationBuilder.CreateIndex(
                name: "IX_Satislar_IkinciStokId",
                table: "Satislar",
                column: "IkinciStokId");

            migrationBuilder.AddForeignKey(
                name: "FK_Satislar_Stoklar_IkinciStokId",
                table: "Satislar",
                column: "IkinciStokId",
                principalTable: "Stoklar",
                principalColumn: "StokId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Satislar_Stoklar_IkinciStokId",
                table: "Satislar");

            migrationBuilder.DropIndex(
                name: "IX_Satislar_IkinciStokId",
                table: "Satislar");

            migrationBuilder.DropColumn(
                name: "IkinciStokId",
                table: "Satislar");
        }
    }
}
