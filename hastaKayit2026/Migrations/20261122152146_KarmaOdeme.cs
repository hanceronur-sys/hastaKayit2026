using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hastaKayit2026.Migrations
{
    /// <inheritdoc />
    public partial class KarmaOdeme : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<decimal>(
                name: "HesapTutar",
                table: "Satislar",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "KrediKartiTutar",
                table: "Satislar",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.AddColumn<decimal>(
                name: "NakitTutar",
                table: "Satislar",
                type: "decimal(18,2)",
                precision: 18,
                scale: 2,
                nullable: false,
                defaultValue: 0m);

            // ⭐ Mevcut satışlar: toplam tutarı, kayıtlı ödeme yöntemine yaz.
            //    (1 = Nakit, 2 = KrediKarti, 3 = Hesap)
            //    Yapılmasaydı eski satışlar düzenlenirken "ödeme toplamı
            //    eşleşmiyor" hatası verirdi.
            migrationBuilder.Sql("UPDATE Satislar SET NakitTutar = ToplamTutar WHERE OdemeYontemi = 1;");
            migrationBuilder.Sql("UPDATE Satislar SET KrediKartiTutar = ToplamTutar WHERE OdemeYontemi = 2;");
            migrationBuilder.Sql("UPDATE Satislar SET HesapTutar = ToplamTutar WHERE OdemeYontemi = 3;");

            migrationBuilder.UpdateData(
                table: "Satislar",
                keyColumn: "SatisId",
                keyValue: 1L,
                columns: new[] { "HesapTutar", "KrediKartiTutar", "NakitTutar" },
                values: new object[] { 0m, 0m, 760m });

            migrationBuilder.UpdateData(
                table: "Satislar",
                keyColumn: "SatisId",
                keyValue: 2L,
                columns: new[] { "HesapTutar", "KrediKartiTutar", "NakitTutar" },
                values: new object[] { 0m, 810m, 0m });

            migrationBuilder.UpdateData(
                table: "Satislar",
                keyColumn: "SatisId",
                keyValue: 3L,
                columns: new[] { "HesapTutar", "KrediKartiTutar", "NakitTutar" },
                values: new object[] { 0m, 990m, 0m });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "HesapTutar",
                table: "Satislar");

            migrationBuilder.DropColumn(
                name: "KrediKartiTutar",
                table: "Satislar");

            migrationBuilder.DropColumn(
                name: "NakitTutar",
                table: "Satislar");
        }
    }
}
