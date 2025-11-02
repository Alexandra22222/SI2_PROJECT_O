using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace SI2_project_management.Migrations
{
    /// <inheritdoc />
    public partial class AddTimZaposleni : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TimZaposleni",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TimId = table.Column<int>(type: "INTEGER", nullable: false),
                    ZaposleniId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TimZaposleni", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TimZaposleni_Tim_TimId",
                        column: x => x.TimId,
                        principalTable: "Tim",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TimZaposleni_Zaposleni_ZaposleniId",
                        column: x => x.ZaposleniId,
                        principalTable: "Zaposleni",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_TimZaposleni_TimId",
                table: "TimZaposleni",
                column: "TimId");

            migrationBuilder.CreateIndex(
                name: "IX_TimZaposleni_ZaposleniId",
                table: "TimZaposleni",
                column: "ZaposleniId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TimZaposleni");
        }
    }
}
