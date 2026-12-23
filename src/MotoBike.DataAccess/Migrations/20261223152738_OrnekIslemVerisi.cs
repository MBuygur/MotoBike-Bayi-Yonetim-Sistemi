using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MotoBike.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class OrnekIslemVerisi : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Araclar",
                keyColumn: "Id",
                keyValue: 3,
                column: "Durum",
                value: "Satildi");

            migrationBuilder.UpdateData(
                table: "Araclar",
                keyColumn: "Id",
                keyValue: 9,
                column: "Durum",
                value: "Satildi");

            migrationBuilder.InsertData(
                table: "Araclar",
                columns: new[] { "Id", "AlisFiyati", "Durum", "IkinciEl", "Km", "ModelId", "ModelYili", "MotorNo", "Renk", "SasiNo", "SatisFiyati" },
                values: new object[] { 11, 38000m, "Stokta", true, 6500, 7, 2024, null, "Kırmızı", "CSNKNO24009901", 44000m });

            migrationBuilder.InsertData(
                table: "Musteriler",
                columns: new[] { "Id", "AdSoyad", "Adres", "Email", "TcKimlikNo", "Telefon" },
                values: new object[,]
                {
                    { 1, "Ahmet Yılmaz", "Örnek Mah. 1. Sok.", null, null, "0555 000 00 01" },
                    { 2, "Ayşe Demir", null, "ayse@ornek.com", null, "0555 000 00 02" },
                    { 3, "Mehmet Kaya", null, null, null, "0555 000 00 03" }
                });

            migrationBuilder.InsertData(
                table: "StokHareketleri",
                columns: new[] { "Id", "Aciklama", "Adet", "Tarih", "Tip", "UrunId" },
                values: new object[,]
                {
                    { 1, "Strada siparişi", 10, new DateTime(2026, 12, 1, 9, 0, 0, 0, DateTimeKind.Unspecified), "Giris", 2 },
                    { 2, "Perakende satış", 2, new DateTime(2026, 12, 12, 14, 0, 0, 0, DateTimeKind.Unspecified), "Cikis", 2 }
                });

            migrationBuilder.InsertData(
                table: "Alislar",
                columns: new[] { "Id", "Aciklama", "AracId", "MusteriId", "Tarih", "Tutar" },
                values: new object[] { 1, "Takas, bakımlı.", 11, 3, new DateTime(2026, 12, 10, 10, 0, 0, 0, DateTimeKind.Unspecified), 38000m });

            migrationBuilder.InsertData(
                table: "Satislar",
                columns: new[] { "Id", "Aciklama", "AracId", "MusteriId", "OdemeTipi", "Tarih", "Tutar" },
                values: new object[,]
                {
                    { 1, null, 3, 1, "Nakit", new DateTime(2026, 12, 15, 11, 30, 0, 0, DateTimeKind.Unspecified), 105750m },
                    { 2, null, 9, 2, "KrediKarti", new DateTime(2026, 12, 18, 15, 0, 0, 0, DateTimeKind.Unspecified), 56270m }
                });

            migrationBuilder.InsertData(
                table: "SatisEvraklari",
                columns: new[] { "EvrakTipiId", "SatisId", "TeslimAlindi" },
                values: new object[,]
                {
                    { 1, 1, true },
                    { 2, 1, true },
                    { 3, 1, true },
                    { 4, 1, true },
                    { 5, 1, false },
                    { 6, 1, false },
                    { 1, 2, true },
                    { 2, 2, true },
                    { 3, 2, true },
                    { 4, 2, true }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Alislar",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "SatisEvraklari",
                keyColumns: new[] { "EvrakTipiId", "SatisId" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                table: "SatisEvraklari",
                keyColumns: new[] { "EvrakTipiId", "SatisId" },
                keyValues: new object[] { 2, 1 });

            migrationBuilder.DeleteData(
                table: "SatisEvraklari",
                keyColumns: new[] { "EvrakTipiId", "SatisId" },
                keyValues: new object[] { 3, 1 });

            migrationBuilder.DeleteData(
                table: "SatisEvraklari",
                keyColumns: new[] { "EvrakTipiId", "SatisId" },
                keyValues: new object[] { 4, 1 });

            migrationBuilder.DeleteData(
                table: "SatisEvraklari",
                keyColumns: new[] { "EvrakTipiId", "SatisId" },
                keyValues: new object[] { 5, 1 });

            migrationBuilder.DeleteData(
                table: "SatisEvraklari",
                keyColumns: new[] { "EvrakTipiId", "SatisId" },
                keyValues: new object[] { 6, 1 });

            migrationBuilder.DeleteData(
                table: "SatisEvraklari",
                keyColumns: new[] { "EvrakTipiId", "SatisId" },
                keyValues: new object[] { 1, 2 });

            migrationBuilder.DeleteData(
                table: "SatisEvraklari",
                keyColumns: new[] { "EvrakTipiId", "SatisId" },
                keyValues: new object[] { 2, 2 });

            migrationBuilder.DeleteData(
                table: "SatisEvraklari",
                keyColumns: new[] { "EvrakTipiId", "SatisId" },
                keyValues: new object[] { 3, 2 });

            migrationBuilder.DeleteData(
                table: "SatisEvraklari",
                keyColumns: new[] { "EvrakTipiId", "SatisId" },
                keyValues: new object[] { 4, 2 });

            migrationBuilder.DeleteData(
                table: "StokHareketleri",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "StokHareketleri",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Araclar",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Musteriler",
                keyColumn: "Id",
                keyValue: 3);

            migrationBuilder.DeleteData(
                table: "Satislar",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Satislar",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.DeleteData(
                table: "Musteriler",
                keyColumn: "Id",
                keyValue: 1);

            migrationBuilder.DeleteData(
                table: "Musteriler",
                keyColumn: "Id",
                keyValue: 2);

            migrationBuilder.UpdateData(
                table: "Araclar",
                keyColumn: "Id",
                keyValue: 3,
                column: "Durum",
                value: "Stokta");

            migrationBuilder.UpdateData(
                table: "Araclar",
                keyColumn: "Id",
                keyValue: 9,
                column: "Durum",
                value: "Stokta");
        }
    }
}
