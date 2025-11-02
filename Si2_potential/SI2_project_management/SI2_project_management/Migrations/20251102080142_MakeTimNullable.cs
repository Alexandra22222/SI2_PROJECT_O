using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SI2_project_management.Migrations
{
    /// <inheritdoc />
    public partial class MakeTimNullable : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AktivnostZaposleni_Aktivnost_AktivnostId",
                table: "AktivnostZaposleni");

            migrationBuilder.DropForeignKey(
                name: "FK_AktivnostZaposleni_Zaposleni_ZaposleniId",
                table: "AktivnostZaposleni");

            migrationBuilder.DropForeignKey(
                name: "FK_Projekat_Tim_TimId",
                table: "Projekat");

            migrationBuilder.DropForeignKey(
                name: "FK_ZadatakZaposleni_Zadatak_ZadatakId",
                table: "ZadatakZaposleni");

            migrationBuilder.DropForeignKey(
                name: "FK_ZadatakZaposleni_Zaposleni_ZaposleniId",
                table: "ZadatakZaposleni");

            migrationBuilder.DropForeignKey(
                name: "FK_Zaposleni_Tim_TimId",
                table: "Zaposleni");

            migrationBuilder.DropIndex(
                name: "IX_Zaposleni_TimId",
                table: "Zaposleni");

            migrationBuilder.DropIndex(
                name: "IX_ZadatakZaposleni_ZadatakId",
                table: "ZadatakZaposleni");

            migrationBuilder.DropIndex(
                name: "IX_ZadatakZaposleni_ZaposleniId",
                table: "ZadatakZaposleni");

            migrationBuilder.DropIndex(
                name: "IX_AktivnostZaposleni_AktivnostId",
                table: "AktivnostZaposleni");

            migrationBuilder.DropIndex(
                name: "IX_AktivnostZaposleni_ZaposleniId",
                table: "AktivnostZaposleni");

            migrationBuilder.DropColumn(
                name: "TimId",
                table: "Zaposleni");

            migrationBuilder.DropColumn(
                name: "ZadatakId",
                table: "ZadatakZaposleni");

            migrationBuilder.DropColumn(
                name: "ZaposleniId",
                table: "ZadatakZaposleni");

            migrationBuilder.DropColumn(
                name: "AktivnostId",
                table: "AktivnostZaposleni");

            migrationBuilder.DropColumn(
                name: "ZaposleniId",
                table: "AktivnostZaposleni");

            migrationBuilder.CreateIndex(
                name: "IX_Zaposleni_IdTima",
                table: "Zaposleni",
                column: "IdTima");

            migrationBuilder.CreateIndex(
                name: "IX_ZadatakZaposleni_IdZadatka",
                table: "ZadatakZaposleni",
                column: "IdZadatka");

            migrationBuilder.CreateIndex(
                name: "IX_ZadatakZaposleni_IdZaposlenog",
                table: "ZadatakZaposleni",
                column: "IdZaposlenog");

            migrationBuilder.CreateIndex(
                name: "IX_Zadatak_StatusZavrsetka",
                table: "Zadatak",
                column: "StatusZavrsetka");

            migrationBuilder.CreateIndex(
                name: "IX_RadniPaket_StatusZavrsetka",
                table: "RadniPaket",
                column: "StatusZavrsetka");

            migrationBuilder.CreateIndex(
                name: "IX_Projekat_StatusZavrsetka",
                table: "Projekat",
                column: "StatusZavrsetka");

            migrationBuilder.CreateIndex(
                name: "IX_AktivnostZaposleni_IdAktivnosti",
                table: "AktivnostZaposleni",
                column: "IdAktivnosti");

            migrationBuilder.CreateIndex(
                name: "IX_AktivnostZaposleni_IdZaposlenog",
                table: "AktivnostZaposleni",
                column: "IdZaposlenog");

            migrationBuilder.CreateIndex(
                name: "IX_Aktivnost_StatusZavrsetka",
                table: "Aktivnost",
                column: "StatusZavrsetka");

            migrationBuilder.AddForeignKey(
                name: "FK_AktivnostZaposleni_Aktivnost_IdAktivnosti",
                table: "AktivnostZaposleni",
                column: "IdAktivnosti",
                principalTable: "Aktivnost",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AktivnostZaposleni_Zaposleni_IdZaposlenog",
                table: "AktivnostZaposleni",
                column: "IdZaposlenog",
                principalTable: "Zaposleni",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Projekat_Tim_TimId",
                table: "Projekat",
                column: "TimId",
                principalTable: "Tim",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);

            migrationBuilder.AddForeignKey(
                name: "FK_ZadatakZaposleni_Zadatak_IdZadatka",
                table: "ZadatakZaposleni",
                column: "IdZadatka",
                principalTable: "Zadatak",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ZadatakZaposleni_Zaposleni_IdZaposlenog",
                table: "ZadatakZaposleni",
                column: "IdZaposlenog",
                principalTable: "Zaposleni",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Zaposleni_Tim_IdTima",
                table: "Zaposleni",
                column: "IdTima",
                principalTable: "Tim",
                principalColumn: "Id",
                onDelete: ReferentialAction.SetNull);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AktivnostZaposleni_Aktivnost_IdAktivnosti",
                table: "AktivnostZaposleni");

            migrationBuilder.DropForeignKey(
                name: "FK_AktivnostZaposleni_Zaposleni_IdZaposlenog",
                table: "AktivnostZaposleni");

            migrationBuilder.DropForeignKey(
                name: "FK_Projekat_Tim_TimId",
                table: "Projekat");

            migrationBuilder.DropForeignKey(
                name: "FK_ZadatakZaposleni_Zadatak_IdZadatka",
                table: "ZadatakZaposleni");

            migrationBuilder.DropForeignKey(
                name: "FK_ZadatakZaposleni_Zaposleni_IdZaposlenog",
                table: "ZadatakZaposleni");

            migrationBuilder.DropForeignKey(
                name: "FK_Zaposleni_Tim_IdTima",
                table: "Zaposleni");

            migrationBuilder.DropIndex(
                name: "IX_Zaposleni_IdTima",
                table: "Zaposleni");

            migrationBuilder.DropIndex(
                name: "IX_ZadatakZaposleni_IdZadatka",
                table: "ZadatakZaposleni");

            migrationBuilder.DropIndex(
                name: "IX_ZadatakZaposleni_IdZaposlenog",
                table: "ZadatakZaposleni");

            migrationBuilder.DropIndex(
                name: "IX_Zadatak_StatusZavrsetka",
                table: "Zadatak");

            migrationBuilder.DropIndex(
                name: "IX_RadniPaket_StatusZavrsetka",
                table: "RadniPaket");

            migrationBuilder.DropIndex(
                name: "IX_Projekat_StatusZavrsetka",
                table: "Projekat");

            migrationBuilder.DropIndex(
                name: "IX_AktivnostZaposleni_IdAktivnosti",
                table: "AktivnostZaposleni");

            migrationBuilder.DropIndex(
                name: "IX_AktivnostZaposleni_IdZaposlenog",
                table: "AktivnostZaposleni");

            migrationBuilder.DropIndex(
                name: "IX_Aktivnost_StatusZavrsetka",
                table: "Aktivnost");

            migrationBuilder.AddColumn<int>(
                name: "TimId",
                table: "Zaposleni",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ZadatakId",
                table: "ZadatakZaposleni",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ZaposleniId",
                table: "ZadatakZaposleni",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "AktivnostId",
                table: "AktivnostZaposleni",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.AddColumn<int>(
                name: "ZaposleniId",
                table: "AktivnostZaposleni",
                type: "INTEGER",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Zaposleni_TimId",
                table: "Zaposleni",
                column: "TimId");

            migrationBuilder.CreateIndex(
                name: "IX_ZadatakZaposleni_ZadatakId",
                table: "ZadatakZaposleni",
                column: "ZadatakId");

            migrationBuilder.CreateIndex(
                name: "IX_ZadatakZaposleni_ZaposleniId",
                table: "ZadatakZaposleni",
                column: "ZaposleniId");

            migrationBuilder.CreateIndex(
                name: "IX_AktivnostZaposleni_AktivnostId",
                table: "AktivnostZaposleni",
                column: "AktivnostId");

            migrationBuilder.CreateIndex(
                name: "IX_AktivnostZaposleni_ZaposleniId",
                table: "AktivnostZaposleni",
                column: "ZaposleniId");

            migrationBuilder.AddForeignKey(
                name: "FK_AktivnostZaposleni_Aktivnost_AktivnostId",
                table: "AktivnostZaposleni",
                column: "AktivnostId",
                principalTable: "Aktivnost",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_AktivnostZaposleni_Zaposleni_ZaposleniId",
                table: "AktivnostZaposleni",
                column: "ZaposleniId",
                principalTable: "Zaposleni",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Projekat_Tim_TimId",
                table: "Projekat",
                column: "TimId",
                principalTable: "Tim",
                principalColumn: "Id");

            migrationBuilder.AddForeignKey(
                name: "FK_ZadatakZaposleni_Zadatak_ZadatakId",
                table: "ZadatakZaposleni",
                column: "ZadatakId",
                principalTable: "Zadatak",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_ZadatakZaposleni_Zaposleni_ZaposleniId",
                table: "ZadatakZaposleni",
                column: "ZaposleniId",
                principalTable: "Zaposleni",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Zaposleni_Tim_TimId",
                table: "Zaposleni",
                column: "TimId",
                principalTable: "Tim",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
