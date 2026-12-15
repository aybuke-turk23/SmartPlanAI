using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace SmartPlan.DataAccess.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Aliskanliklar",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    Siklik = table.Column<int>(type: "int", nullable: false),
                    HaftalikHedef = table.Column<int>(type: "int", nullable: false),
                    BaslangicTarihi = table.Column<DateOnly>(type: "date", nullable: false),
                    AktifMi = table.Column<bool>(type: "bit", nullable: false),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Aliskanliklar", x => x.Id);
                    table.CheckConstraint("CK_Aliskanliklar_HaftalikHedef", "[HaftalikHedef] BETWEEN 1 AND 7");
                });

            migrationBuilder.CreateTable(
                name: "Kategoriler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Ad = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Renk = table.Column<string>(type: "nvarchar(7)", maxLength: 7, nullable: true),
                    Aciklama = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kategoriler", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "AliskanlikKayitlari",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    AliskanlikId = table.Column<int>(type: "int", nullable: false),
                    Tarih = table.Column<DateOnly>(type: "date", nullable: false),
                    Not = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AliskanlikKayitlari", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AliskanlikKayitlari_Aliskanliklar_AliskanlikId",
                        column: x => x.AliskanlikId,
                        principalTable: "Aliskanliklar",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Gorevler",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Baslik = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Aciklama = table.Column<string>(type: "nvarchar(2000)", maxLength: 2000, nullable: true),
                    Oncelik = table.Column<int>(type: "int", nullable: false),
                    Durum = table.Column<int>(type: "int", nullable: false),
                    SonTarih = table.Column<DateTime>(type: "datetime2", nullable: true),
                    TahminiSureDakika = table.Column<int>(type: "int", nullable: true),
                    TamamlanmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: true),
                    KategoriId = table.Column<int>(type: "int", nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Gorevler", x => x.Id);
                    table.CheckConstraint("CK_Gorevler_TahminiSure", "[TahminiSureDakika] IS NULL OR [TahminiSureDakika] > 0");
                    table.ForeignKey(
                        name: "FK_Gorevler_Kategoriler_KategoriId",
                        column: x => x.KategoriId,
                        principalTable: "Kategoriler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.CreateTable(
                name: "PlanOgeleri",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Baslik = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: false),
                    Baslangic = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Bitis = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Notlar = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: true),
                    GorevId = table.Column<int>(type: "int", nullable: true),
                    OlusturmaTarihi = table.Column<DateTime>(type: "datetime2", nullable: false),
                    GuncellemeTarihi = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlanOgeleri", x => x.Id);
                    table.CheckConstraint("CK_PlanOgeleri_Zaman", "[Bitis] > [Baslangic]");
                    table.ForeignKey(
                        name: "FK_PlanOgeleri_Gorevler_GorevId",
                        column: x => x.GorevId,
                        principalTable: "Gorevler",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.InsertData(
                table: "Kategoriler",
                columns: new[] { "Id", "Aciklama", "Ad", "GuncellemeTarihi", "OlusturmaTarihi", "Renk" },
                values: new object[,]
                {
                    { 1, null, "İş", null, new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "#1E88E5" },
                    { 2, null, "Okul", null, new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "#8E24AA" },
                    { 3, null, "Kişisel", null, new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "#43A047" },
                    { 4, null, "Sağlık", null, new DateTime(2026, 12, 15, 0, 0, 0, 0, DateTimeKind.Unspecified), "#E53935" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_AliskanlikKayitlari_AliskanlikId_Tarih",
                table: "AliskanlikKayitlari",
                columns: new[] { "AliskanlikId", "Tarih" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Gorevler_Durum",
                table: "Gorevler",
                column: "Durum");

            migrationBuilder.CreateIndex(
                name: "IX_Gorevler_KategoriId",
                table: "Gorevler",
                column: "KategoriId");

            migrationBuilder.CreateIndex(
                name: "IX_Gorevler_SonTarih",
                table: "Gorevler",
                column: "SonTarih");

            migrationBuilder.CreateIndex(
                name: "IX_Kategoriler_Ad",
                table: "Kategoriler",
                column: "Ad",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_PlanOgeleri_Baslangic",
                table: "PlanOgeleri",
                column: "Baslangic");

            migrationBuilder.CreateIndex(
                name: "IX_PlanOgeleri_GorevId",
                table: "PlanOgeleri",
                column: "GorevId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AliskanlikKayitlari");

            migrationBuilder.DropTable(
                name: "PlanOgeleri");

            migrationBuilder.DropTable(
                name: "Aliskanliklar");

            migrationBuilder.DropTable(
                name: "Gorevler");

            migrationBuilder.DropTable(
                name: "Kategoriler");
        }
    }
}
