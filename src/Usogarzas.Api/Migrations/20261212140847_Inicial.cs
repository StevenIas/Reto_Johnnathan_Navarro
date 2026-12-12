using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Usogarzas.Api.Migrations
{
    /// <inheritdoc />
    public partial class Inicial : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Predios",
                columns: table => new
                {
                    Codigo = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    UsuarioId = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    LateralCodigo = table.Column<string>(type: "TEXT", maxLength: 10, nullable: false),
                    Tramo = table.Column<string>(type: "TEXT", maxLength: 10, nullable: false),
                    AreaHa = table.Column<decimal>(type: "TEXT", precision: 9, scale: 2, nullable: false),
                    CaudalMaxLps = table.Column<int>(type: "INTEGER", nullable: false),
                    AsignacionMensualM3 = table.Column<decimal>(type: "TEXT", precision: 12, scale: 2, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Predios", x => x.Codigo);
                });

            migrationBuilder.CreateTable(
                name: "Turnos",
                columns: table => new
                {
                    Id = table.Column<Guid>(type: "TEXT", nullable: false),
                    PredioCodigo = table.Column<string>(type: "TEXT", maxLength: 20, nullable: false),
                    LateralCodigo = table.Column<string>(type: "TEXT", maxLength: 10, nullable: false),
                    Inicio = table.Column<long>(type: "INTEGER", nullable: false),
                    Fin = table.Column<long>(type: "INTEGER", nullable: false),
                    CaudalLps = table.Column<int>(type: "INTEGER", nullable: false),
                    CaudalTomaLps = table.Column<decimal>(type: "TEXT", precision: 9, scale: 3, nullable: false),
                    VolumenM3 = table.Column<decimal>(type: "TEXT", precision: 12, scale: 2, nullable: false),
                    Estado = table.Column<string>(type: "TEXT", maxLength: 15, nullable: false),
                    RegistradoEn = table.Column<long>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Turnos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Turnos_Predios_PredioCodigo",
                        column: x => x.PredioCodigo,
                        principalTable: "Predios",
                        principalColumn: "Codigo",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Predios_UsuarioId",
                table: "Predios",
                column: "UsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_Turnos_LateralCodigo_Inicio",
                table: "Turnos",
                columns: new[] { "LateralCodigo", "Inicio" });

            migrationBuilder.CreateIndex(
                name: "IX_Turnos_PredioCodigo_Inicio",
                table: "Turnos",
                columns: new[] { "PredioCodigo", "Inicio" });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Turnos");

            migrationBuilder.DropTable(
                name: "Predios");
        }
    }
}
