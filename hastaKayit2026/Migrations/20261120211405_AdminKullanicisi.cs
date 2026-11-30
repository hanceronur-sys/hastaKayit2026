using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hastaKayit2026.Migrations
{
    /// <inheritdoc />
    public partial class AdminKullanicisi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "KullaniciId",
                keyValue: 1L,
                column: "SifreHash",
                value: "AQAAAAIAAYagAAAAEO5lkmvtJlk7lV/PfOnCTNDJ0PzEBqPoKhQt+A8Y9ySMZDslMT/ZzRDR6mtcEO8isA==");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Kullanicilar",
                keyColumn: "KullaniciId",
                keyValue: 1L,
                column: "SifreHash",
                value: "33ae2b4dac7961ecf4857ada0e67e75c98833465e882106b995050ea652af9a8");
        }
    }
}
