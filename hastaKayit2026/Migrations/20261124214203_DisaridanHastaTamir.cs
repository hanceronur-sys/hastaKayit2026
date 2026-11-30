using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace hastaKayit2026.Migrations
{
    /// <inheritdoc />
    public partial class DisaridanHastaTamir : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AlterColumn<long>(
                name: "HastaId",
                table: "TamirBakimlar",
                type: "bigint",
                nullable: true,
                oldClrType: typeof(long),
                oldType: "bigint");

            migrationBuilder.AddColumn<string>(
                name: "DisHastaAdSoyad",
                table: "TamirBakimlar",
                type: "nvarchar(200)",
                maxLength: 200,
                nullable: true);

            migrationBuilder.AddColumn<string>(
                name: "DisHastaTelefon",
                table: "TamirBakimlar",
                type: "nvarchar(20)",
                maxLength: 20,
                nullable: true);

            migrationBuilder.UpdateData(
                table: "TamirBakimlar",
                keyColumn: "TamirBakimId",
                keyValue: 1L,
                columns: new[] { "DisHastaAdSoyad", "DisHastaTelefon" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TamirBakimlar",
                keyColumn: "TamirBakimId",
                keyValue: 2L,
                columns: new[] { "DisHastaAdSoyad", "DisHastaTelefon" },
                values: new object[] { null, null });

            migrationBuilder.UpdateData(
                table: "TamirBakimlar",
                keyColumn: "TamirBakimId",
                keyValue: 3L,
                columns: new[] { "DisHastaAdSoyad", "DisHastaTelefon" },
                values: new object[] { null, null });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "DisHastaAdSoyad",
                table: "TamirBakimlar");

            migrationBuilder.DropColumn(
                name: "DisHastaTelefon",
                table: "TamirBakimlar");

            migrationBuilder.AlterColumn<long>(
                name: "HastaId",
                table: "TamirBakimlar",
                type: "bigint",
                nullable: false,
                defaultValue: 0L,
                oldClrType: typeof(long),
                oldType: "bigint",
                oldNullable: true);
        }
    }
}
