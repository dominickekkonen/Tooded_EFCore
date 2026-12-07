using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace Tooded_EFCore.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Kasutajad",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nimi = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Email = table.Column<string>(type: "TEXT", maxLength: 254, nullable: false),
                    ParoolHash = table.Column<string>(type: "TEXT", maxLength: 200, nullable: false),
                    Roll = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kasutajad", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Kategooriad",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Kategooria_nimetus = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Kirjeldus = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Kategooriad", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Tellimused",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    KasutajaId = table.Column<int>(type: "INTEGER", nullable: false),
                    OstjaNimi = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    OstjaEmail = table.Column<string>(type: "TEXT", maxLength: 254, nullable: false),
                    Aeg = table.Column<DateTime>(type: "TEXT", nullable: false),
                    Summa = table.Column<decimal>(type: "TEXT", precision: 10, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tellimused", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Tellimused_Kasutajad_KasutajaId",
                        column: x => x.KasutajaId,
                        principalTable: "Kasutajad",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Tooted",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Toodenimetus = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Kogus = table.Column<int>(type: "INTEGER", nullable: false),
                    Hind = table.Column<decimal>(type: "TEXT", precision: 10, scale: 2, nullable: false),
                    Pilt = table.Column<string>(type: "TEXT", maxLength: 200, nullable: true),
                    KategooriaId = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Tooted", x => x.Id);
                    table.CheckConstraint("CK_Tooted_Kogus", "Kogus >= 0");
                    table.ForeignKey(
                        name: "FK_Tooted_Kategooriad_KategooriaId",
                        column: x => x.KategooriaId,
                        principalTable: "Kategooriad",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TellimuseRead",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    TellimusId = table.Column<int>(type: "INTEGER", nullable: false),
                    ToodeId = table.Column<int>(type: "INTEGER", nullable: true),
                    ToodeNimi = table.Column<string>(type: "TEXT", maxLength: 100, nullable: false),
                    Kogus = table.Column<int>(type: "INTEGER", nullable: false),
                    Hind = table.Column<decimal>(type: "TEXT", precision: 10, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TellimuseRead", x => x.Id);
                    table.CheckConstraint("CK_Read_Kogus", "Kogus > 0");
                    table.ForeignKey(
                        name: "FK_TellimuseRead_Tellimused_TellimusId",
                        column: x => x.TellimusId,
                        principalTable: "Tellimused",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TellimuseRead_Tooted_ToodeId",
                        column: x => x.ToodeId,
                        principalTable: "Tooted",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.SetNull);
                });

            migrationBuilder.InsertData(
                table: "Kategooriad",
                columns: new[] { "Id", "Kategooria_nimetus", "Kirjeldus" },
                values: new object[,]
                {
                    { 1, "Joogid", null },
                    { 2, "Puu- ja köögiviljad", null },
                    { 3, "Maiustused", null }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Kasutajad_Email",
                table: "Kasutajad",
                column: "Email",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Kategooriad_Kategooria_nimetus",
                table: "Kategooriad",
                column: "Kategooria_nimetus",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Tellimused_KasutajaId",
                table: "Tellimused",
                column: "KasutajaId");

            migrationBuilder.CreateIndex(
                name: "IX_TellimuseRead_TellimusId",
                table: "TellimuseRead",
                column: "TellimusId");

            migrationBuilder.CreateIndex(
                name: "IX_TellimuseRead_ToodeId",
                table: "TellimuseRead",
                column: "ToodeId");

            migrationBuilder.CreateIndex(
                name: "IX_Tooted_KategooriaId",
                table: "Tooted",
                column: "KategooriaId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TellimuseRead");

            migrationBuilder.DropTable(
                name: "Tellimused");

            migrationBuilder.DropTable(
                name: "Tooted");

            migrationBuilder.DropTable(
                name: "Kasutajad");

            migrationBuilder.DropTable(
                name: "Kategooriad");
        }
    }
}
