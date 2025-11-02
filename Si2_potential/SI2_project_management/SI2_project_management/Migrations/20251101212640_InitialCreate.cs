using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SI2_project_management.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Tim",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Ime = table.Column<string>(type: "TEXT", maxLength: 150, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tim", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Projekat",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Ime = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    DatumPravljenja = table.Column<DateTime>(type: "TEXT", nullable: false),
                    VremeZaRad = table.Column<decimal>(type: "TEXT", nullable: false),
                    TimId = table.Column<int>(type: "INTEGER", nullable: true),
                    StatusZavrsetka = table.Column<bool>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Projekat", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Projekat_Tim_TimId",
                        column: x => x.TimId,
                        principalTable: "Tim",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Zaposleni",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Ime = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Prezime = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    RadniSati = table.Column<decimal>(type: "TEXT", nullable: false),
                    IdTima = table.Column<int>(type: "INTEGER", nullable: true),
                    TimId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Zaposleni", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Zaposleni_Tim_TimId",
                        column: x => x.TimId,
                        principalTable: "Tim",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "RadniPaket",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Ime = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    StatusZavrsetka = table.Column<bool>(type: "INTEGER", maxLength: 100, nullable: false),
                    DatumPravljenja = table.Column<DateTime>(type: "TEXT", nullable: false),
                    VremeZaRad = table.Column<decimal>(type: "TEXT", nullable: false),
                    ProjekatId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RadniPaket", x => x.Id);
                    table.ForeignKey(
                        name: "FK_RadniPaket_Projekat_ProjekatId",
                        column: x => x.ProjekatId,
                        principalTable: "Projekat",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Zadatak",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Ime = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    StatusZavrsetka = table.Column<bool>(type: "INTEGER", maxLength: 100, nullable: false),
                    DatumPravljenja = table.Column<DateTime>(type: "TEXT", nullable: false),
                    VremeZaRad = table.Column<decimal>(type: "TEXT", nullable: false),
                    RadniPaketId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Zadatak", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Zadatak_RadniPaket_RadniPaketId",
                        column: x => x.RadniPaketId,
                        principalTable: "RadniPaket",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Aktivnost",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Ime = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    StatusZavrsetka = table.Column<bool>(type: "INTEGER", maxLength: 100, nullable: false),
                    DatumPravljenja = table.Column<DateTime>(type: "TEXT", nullable: false),
                    VremeZaRad = table.Column<decimal>(type: "TEXT", nullable: false),
                    ZadatakId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Aktivnost", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Aktivnost_Zadatak_ZadatakId",
                        column: x => x.ZadatakId,
                        principalTable: "Zadatak",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "ZadatakZaposleni",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    IdZaposlenog = table.Column<int>(type: "INTEGER", nullable: false),
                    ZaposleniId = table.Column<int>(type: "INTEGER", nullable: false),
                    IdZadatka = table.Column<int>(type: "INTEGER", nullable: false),
                    ZadatakId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ZadatakZaposleni", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ZadatakZaposleni_Zadatak_ZadatakId",
                        column: x => x.ZadatakId,
                        principalTable: "Zadatak",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_ZadatakZaposleni_Zaposleni_ZaposleniId",
                        column: x => x.ZaposleniId,
                        principalTable: "Zaposleni",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "AktivnostZaposleni",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    IdZaposlenog = table.Column<int>(type: "INTEGER", nullable: false),
                    ZaposleniId = table.Column<int>(type: "INTEGER", nullable: false),
                    IdAktivnosti = table.Column<int>(type: "INTEGER", nullable: false),
                    AktivnostId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_AktivnostZaposleni", x => x.Id);
                    table.ForeignKey(
                        name: "FK_AktivnostZaposleni_Aktivnost_AktivnostId",
                        column: x => x.AktivnostId,
                        principalTable: "Aktivnost",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_AktivnostZaposleni_Zaposleni_ZaposleniId",
                        column: x => x.ZaposleniId,
                        principalTable: "Zaposleni",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Aktivnost_ZadatakId",
                table: "Aktivnost",
                column: "ZadatakId");

            migrationBuilder.CreateIndex(
                name: "IX_AktivnostZaposleni_AktivnostId",
                table: "AktivnostZaposleni",
                column: "AktivnostId");

            migrationBuilder.CreateIndex(
                name: "IX_AktivnostZaposleni_ZaposleniId",
                table: "AktivnostZaposleni",
                column: "ZaposleniId");

            migrationBuilder.CreateIndex(
                name: "IX_Projekat_TimId",
                table: "Projekat",
                column: "TimId");

            migrationBuilder.CreateIndex(
                name: "IX_RadniPaket_ProjekatId",
                table: "RadniPaket",
                column: "ProjekatId");

            migrationBuilder.CreateIndex(
                name: "IX_Zadatak_RadniPaketId",
                table: "Zadatak",
                column: "RadniPaketId");

            migrationBuilder.CreateIndex(
                name: "IX_ZadatakZaposleni_ZadatakId",
                table: "ZadatakZaposleni",
                column: "ZadatakId");

            migrationBuilder.CreateIndex(
                name: "IX_ZadatakZaposleni_ZaposleniId",
                table: "ZadatakZaposleni",
                column: "ZaposleniId");

            migrationBuilder.CreateIndex(
                name: "IX_Zaposleni_TimId",
                table: "Zaposleni",
                column: "TimId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "AktivnostZaposleni");

            migrationBuilder.DropTable(
                name: "ZadatakZaposleni");

            migrationBuilder.DropTable(
                name: "Aktivnost");

            migrationBuilder.DropTable(
                name: "Zaposleni");

            migrationBuilder.DropTable(
                name: "Zadatak");

            migrationBuilder.DropTable(
                name: "RadniPaket");

            migrationBuilder.DropTable(
                name: "Projekat");

            migrationBuilder.DropTable(
                name: "Tim");
        }
    }
}
