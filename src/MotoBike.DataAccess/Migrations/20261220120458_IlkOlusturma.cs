using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MotoBike.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class IlkOlusturma : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "EvrakTipleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EvrakTipleri", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Kategoriler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kategoriler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Markalar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Markalar", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Musteriler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AdSoyad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    TcKimlikNo = table.Column<string>(type: "nchar(11)", fixedLength: true, maxLength: 11, nullable: true),
                    Telefon = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Email = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true),
                    Adres = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Musteriler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Modeller",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    MarkaId = table.Column<int>(type: "int", nullable: false),
                    Ad = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    TekerSayisi = table.Column<int>(type: "int", nullable: false),
                    NakitFiyat = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    TaksitliFiyat = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    KritikStok = table.Column<int>(type: "int", nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    ModelTipi = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    MotorHacmiCc = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    GucKw = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    UretimGuvencesi = table.Column<bool>(type: "bit", nullable: true),
                    JantBoyu = table.Column<int>(type: "int", nullable: true),
                    MotorGucuW = table.Column<int>(type: "int", nullable: true),
                    BataryaAh = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    Katlanir = table.Column<bool>(type: "bit", nullable: true),
                    MenzilKm = table.Column<int>(type: "int", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Modeller", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Modeller_Markalar_MarkaId",
                        column: x => x.MarkaId,
                        principalTable: "Markalar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Urunler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    KategoriId = table.Column<int>(type: "int", nullable: false),
                    MarkaId = table.Column<int>(type: "int", nullable: true),
                    StokKodu = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Ad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    StokAdedi = table.Column<int>(type: "int", nullable: false),
                    KritikStok = table.Column<int>(type: "int", nullable: false),
                    SatisFiyati = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Urunler", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Urunler_Kategoriler_KategoriId",
                        column: x => x.KategoriId,
                        principalTable: "Kategoriler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Urunler_Markalar_MarkaId",
                        column: x => x.MarkaId,
                        principalTable: "Markalar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "Araclar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    ModelId = table.Column<int>(type: "int", nullable: false),
                    SasiNo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    MotorNo = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: true),
                    Renk = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    ModelYili = table.Column<int>(type: "int", nullable: false),
                    Km = table.Column<int>(type: "int", nullable: false),
                    AlisFiyati = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: true),
                    SatisFiyati = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Durum = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IkinciEl = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Araclar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Araclar_Modeller_ModelId",
                        column: x => x.ModelId,
                        principalTable: "Modeller",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "StokHareketleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    UrunId = table.Column<int>(type: "int", nullable: false),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Tip = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Adet = table.Column<int>(type: "int", nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_StokHareketleri", x => x.Id);
                    table.ForeignKey(
                        name: "FK_StokHareketleri_Urunler_UrunId",
                        column: x => x.UrunId,
                        principalTable: "Urunler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Alislar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AracId = table.Column<int>(type: "int", nullable: false),
                    MusteriId = table.Column<int>(type: "int", nullable: false),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Tutar = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Alislar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Alislar_Araclar_AracId",
                        column: x => x.AracId,
                        principalTable: "Araclar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Alislar_Musteriler_MusteriId",
                        column: x => x.MusteriId,
                        principalTable: "Musteriler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Satislar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AracId = table.Column<int>(type: "int", nullable: false),
                    MusteriId = table.Column<int>(type: "int", nullable: false),
                    Tarih = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Tutar = table.Column<decimal>(type: "decimal(18,2)", precision: 18, scale: 2, nullable: false),
                    OdemeTipi = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Satislar", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Satislar_Araclar_AracId",
                        column: x => x.AracId,
                        principalTable: "Araclar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Satislar_Musteriler_MusteriId",
                        column: x => x.MusteriId,
                        principalTable: "Musteriler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "SatisEvraklari",
                columns: table => new
                {
                    SatisId = table.Column<int>(type: "int", nullable: false),
                    EvrakTipiId = table.Column<int>(type: "int", nullable: false),
                    TeslimAlindi = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_SatisEvraklari", x => new { x.SatisId, x.EvrakTipiId });
                    table.ForeignKey(
                        name: "FK_SatisEvraklari_EvrakTipleri_EvrakTipiId",
                        column: x => x.EvrakTipiId,
                        principalTable: "EvrakTipleri",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_SatisEvraklari_Satislar_SatisId",
                        column: x => x.SatisId,
                        principalTable: "Satislar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "EvrakTipleri",
                columns: new[] { "Id", "Ad" },
                values: new object[,]
                {
                    { 1, "Kimlik fotokopisi" },
                    { 2, "Fatura" },
                    { 3, "Garanti belgesi" },
                    { 4, "Teslim tutanağı" },
                    { 5, "Trafik sigortası" },
                    { 6, "Tescil / plaka" }
                });

            migrationBuilder.InsertData(
                table: "Kategoriler",
                columns: new[] { "Id", "Ad" },
                values: new object[,]
                {
                    { 1, "Dönüşüm Kiti" },
                    { 2, "Aydınlatma" },
                    { 3, "Lastik" },
                    { 4, "Pedal ve Sele" },
                    { 5, "Yedek Parça" },
                    { 6, "Kask ve Ekipman" }
                });

            migrationBuilder.InsertData(
                table: "Markalar",
                columns: new[] { "Id", "Ad" },
                values: new object[,]
                {
                    { 1, "CSN Motor" },
                    { 2, "Strada" },
                    { 3, "Rubena" }
                });

            migrationBuilder.InsertData(
                table: "Modeller",
                columns: new[] { "Id", "Aciklama", "Ad", "GucKw", "KritikStok", "MarkaId", "ModelTipi", "MotorHacmiCc", "NakitFiyat", "TaksitliFiyat", "TekerSayisi", "UretimGuvencesi" },
                values: new object[,]
                {
                    { 1, null, "Wigo", 6.8m, 2, 1, "Benzinli", 124m, 98500m, 110500m, 2, false },
                    { 2, null, "Blaze", 6.8m, 2, 1, "Benzinli", 124m, 105750m, 117500m, 2, true },
                    { 3, null, "Arrebol 125", 6.9m, 2, 1, "Benzinli", 124.5m, 90000m, 101000m, 2, true },
                    { 4, null, "Elegance", 6.8m, 2, 1, "Benzinli", 124.6m, 98000m, 112500m, 2, false },
                    { 5, null, "Dakar 150", 9.5m, 2, 1, "Benzinli", 149.6m, 127000m, 156000m, 2, false },
                    { 6, null, "Beauty 125", 6.5m, 2, 1, "Benzinli", 124.6m, 94250m, 105750m, 2, true },
                    { 7, null, "Kano 50", 2.4m, 2, 1, "Benzinli", 49.6m, 55000m, 65000m, 2, true },
                    { 8, null, "Smash", 2.5m, 2, 1, "Benzinli", 49m, 48000m, 58250m, 2, false },
                    { 9, null, "Pluton", 1.9m, 2, 1, "Benzinli", 49.6m, 61500m, 70000m, 2, false },
                    { 10, null, "CSN Pro (Tel Jant)", 2.2m, 2, 1, "Benzinli", 50m, 70500m, 81000m, 2, false },
                    { 11, null, "CSN Pro (Çelik Jant)", 2.2m, 2, 1, "Benzinli", 50m, 67900m, 78000m, 2, false },
                    { 12, "Kabin, branda ve stepne dahil. 5 vites + geri vites.", "Truck", 9.1m, 2, 1, "Benzinli", 193.2m, 195000m, 230000m, 3, false }
                });

            migrationBuilder.InsertData(
                table: "Modeller",
                columns: new[] { "Id", "Aciklama", "Ad", "KritikStok", "MarkaId", "MenzilKm", "ModelTipi", "MotorGucuW", "NakitFiyat", "TaksitliFiyat", "TekerSayisi" },
                values: new object[,]
                {
                    { 13, null, "Confident Pro", 2, 1, 49, "ElektrikliMotosiklet", 2500, 135000m, 149900m, 2 },
                    { 14, null, "Confident Eco", 2, 1, 47, "ElektrikliMotosiklet", 1500, 115000m, 127750m, 2 },
                    { 15, null, "Portofino", 2, 1, 42, "ElektrikliMotosiklet", 1200, 85000m, 94000m, 2 },
                    { 16, null, "Smart", 2, 1, 45, "ElektrikliMotosiklet", 1000, 68000m, 78750m, 2 },
                    { 17, null, "Fayton", 2, 1, 55, "ElektrikliMotosiklet", 1000, 82000m, 91000m, 2 },
                    { 18, "Kargo modeli. Kabin ve branda dahil.", "Worker", 2, 1, 72, "ElektrikliMotosiklet", 1200, 106000m, 122500m, 3 },
                    { 19, null, "T08", 2, 1, 70, "ElektrikliMotosiklet", 1500, 120000m, 136500m, 2 },
                    { 20, null, "Atlas", 2, 1, 50, "ElektrikliMotosiklet", 1200, 113250m, 130000m, 2 },
                    { 21, null, "Mini Carrier", 2, 1, 45, "ElektrikliMotosiklet", 1000, 73550m, 82250m, 2 },
                    { 22, null, "Tank", 2, 1, 70, "ElektrikliMotosiklet", 2000, 76500m, 85000m, 2 },
                    { 23, null, "Slender", 2, 1, 65, "ElektrikliMotosiklet", 2000, 53500m, 59000m, 2 },
                    { 24, null, "Leopar", 2, 1, 70, "ElektrikliMotosiklet", 2000, 61000m, 68500m, 2 },
                    { 25, null, "Tornado", 2, 1, 75, "ElektrikliMotosiklet", 1500, 50000m, 56000m, 2 },
                    { 26, null, "Danilo", 2, 1, 70, "ElektrikliMotosiklet", 2000, 54000m, 61000m, 2 },
                    { 27, null, "Cosy", 2, 1, 40, "ElektrikliMotosiklet", 600, 28250m, 33250m, 2 }
                });

            migrationBuilder.InsertData(
                table: "Modeller",
                columns: new[] { "Id", "Aciklama", "Ad", "BataryaAh", "JantBoyu", "Katlanir", "KritikStok", "MarkaId", "ModelTipi", "MotorGucuW", "NakitFiyat", "TaksitliFiyat", "TekerSayisi" },
                values: new object[,]
                {
                    { 28, "Şehir tipi, gizli batarya, hidrolik fren.", "E-Lite", 13m, 28, false, 1, 2, "ElektrikliBisiklet", 250, 56270m, null, 2 },
                    { 29, null, "E-Next", 12.8m, 20, true, 1, 2, "ElektrikliBisiklet", 250, 56770m, null, 2 },
                    { 30, null, "E-Rapido", null, 20, true, 1, 2, "ElektrikliBisiklet", 250, 35600m, null, 2 },
                    { 31, "Yüksek torklu performans modeli.", "E-Monster", null, 20, true, 1, 2, "ElektrikliBisiklet", 250, 59700m, null, 2 },
                    { 32, "Fat bike, hidrolik disk fren.", "E-Bro", null, 20, true, 1, 2, "ElektrikliBisiklet", 250, 39970m, null, 2 },
                    { 33, "Fat bike.", "E-Sis", null, 20, false, 1, 2, "ElektrikliBisiklet", 250, 34900m, null, 2 },
                    { 34, "Fat bike, çift amortisör.", "E-Moto", null, 20, false, 1, 2, "ElektrikliBisiklet", 250, 51890m, null, 2 },
                    { 35, "Performans, hidrolik disk fren.", "E-Gecko", null, 29, false, 1, 2, "ElektrikliBisiklet", 250, 149970m, null, 2 },
                    { 36, "Üç teker, hidrolik disk fren.", "E-Trio", null, 20, false, 1, 2, "ElektrikliBisiklet", 250, 127000m, null, 3 },
                    { 37, "Üç teker, hidrolik disk fren.", "E-Vibe", null, 20, false, 1, 2, "ElektrikliBisiklet", 250, 69700m, null, 3 },
                    { 38, "Üç teker, mekanik disk fren.", "E-Vo", null, 24, false, 1, 2, "ElektrikliBisiklet", 250, 52390m, null, 3 }
                });

            migrationBuilder.InsertData(
                table: "Urunler",
                columns: new[] { "Id", "Ad", "KategoriId", "KritikStok", "MarkaId", "SatisFiyati", "StokAdedi", "StokKodu" },
                values: new object[,]
                {
                    { 1, "350W Elektrikli Bisiklet Dönüşüm Kiti", 1, 1, 2, 29900m, 2, "STR-KIT350" },
                    { 2, "ST-600 Çift Yönlü Şarjlı Far", 2, 3, 2, 649m, 8, "STR-ST600" },
                    { 3, "ST-700 Şarjlı Ön Far", 2, 3, 2, 649m, 5, "STR-ST700" },
                    { 4, "R-30 Şarjlı Arka Lamba", 2, 3, 2, 359m, 2, "STR-R30" },
                    { 5, "Rubena 20x4.00 Road Lastik", 3, 4, 3, 1099m, 6, "RUB-2040-RD" },
                    { 6, "Rubena 20x4.00 Off Road Lastik", 3, 4, 3, 1099m, 1, "RUB-2040-OF" }
                });

            migrationBuilder.InsertData(
                table: "Araclar",
                columns: new[] { "Id", "AlisFiyati", "Durum", "IkinciEl", "Km", "ModelId", "ModelYili", "MotorNo", "Renk", "SasiNo", "SatisFiyati" },
                values: new object[,]
                {
                    { 1, null, "Stokta", false, 0, 2, 2026, null, "Kırmızı", "CSNBLZ26000101", 105750m },
                    { 2, null, "Stokta", false, 0, 2, 2026, null, "Siyah", "CSNBLZ26000102", 105750m },
                    { 3, null, "Stokta", false, 0, 2, 2026, null, "Siyah", "CSNBLZ26000103", 105750m },
                    { 4, null, "Stokta", false, 0, 5, 2026, null, "Beyaz", "CSNDKR26000201", 127000m },
                    { 5, null, "Stokta", false, 0, 7, 2026, null, "Mavi", "CSNKNO26000301", 55000m },
                    { 6, null, "Stokta", false, 0, 13, 2026, null, "Gri", "CSNCFP26000401", 135000m },
                    { 7, null, "Stokta", false, 0, 18, 2026, null, "Beyaz", "CSNWRK26000501", 106000m },
                    { 8, null, "Stokta", false, 0, 28, 2026, null, "Siyah", "STRLIT26000601", 56270m },
                    { 9, null, "Stokta", false, 0, 28, 2026, null, "Beyaz", "STRLIT26000602", 56270m },
                    { 10, null, "Stokta", false, 0, 32, 2026, null, "Turuncu", "STRBRO26000701", 39970m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Alislar_AracId",
                table: "Alislar",
                column: "AracId");

            migrationBuilder.CreateIndex(
                name: "IX_Alislar_MusteriId",
                table: "Alislar",
                column: "MusteriId");

            migrationBuilder.CreateIndex(
                name: "IX_Araclar_ModelId",
                table: "Araclar",
                column: "ModelId");

            migrationBuilder.CreateIndex(
                name: "IX_Araclar_SasiNo",
                table: "Araclar",
                column: "SasiNo",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_EvrakTipleri_Ad",
                table: "EvrakTipleri",
                column: "Ad",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Kategoriler_Ad",
                table: "Kategoriler",
                column: "Ad",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Markalar_Ad",
                table: "Markalar",
                column: "Ad",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Modeller_MarkaId_Ad",
                table: "Modeller",
                columns: new[] { "MarkaId", "Ad" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Musteriler_TcKimlikNo",
                table: "Musteriler",
                column: "TcKimlikNo",
                unique: true,
                filter: "[TcKimlikNo] IS NOT NULL");

            migrationBuilder.CreateIndex(
                name: "IX_SatisEvraklari_EvrakTipiId",
                table: "SatisEvraklari",
                column: "EvrakTipiId");

            migrationBuilder.CreateIndex(
                name: "IX_Satislar_AracId",
                table: "Satislar",
                column: "AracId");

            migrationBuilder.CreateIndex(
                name: "IX_Satislar_MusteriId",
                table: "Satislar",
                column: "MusteriId");

            migrationBuilder.CreateIndex(
                name: "IX_StokHareketleri_UrunId",
                table: "StokHareketleri",
                column: "UrunId");

            migrationBuilder.CreateIndex(
                name: "IX_Urunler_KategoriId",
                table: "Urunler",
                column: "KategoriId");

            migrationBuilder.CreateIndex(
                name: "IX_Urunler_MarkaId",
                table: "Urunler",
                column: "MarkaId");

            migrationBuilder.CreateIndex(
                name: "IX_Urunler_StokKodu",
                table: "Urunler",
                column: "StokKodu",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Alislar");

            migrationBuilder.DropTable(
                name: "SatisEvraklari");

            migrationBuilder.DropTable(
                name: "StokHareketleri");

            migrationBuilder.DropTable(
                name: "EvrakTipleri");

            migrationBuilder.DropTable(
                name: "Satislar");

            migrationBuilder.DropTable(
                name: "Urunler");

            migrationBuilder.DropTable(
                name: "Araclar");

            migrationBuilder.DropTable(
                name: "Musteriler");

            migrationBuilder.DropTable(
                name: "Kategoriler");

            migrationBuilder.DropTable(
                name: "Modeller");

            migrationBuilder.DropTable(
                name: "Markalar");
        }
    }
}
