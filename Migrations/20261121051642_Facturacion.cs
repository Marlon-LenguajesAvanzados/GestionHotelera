using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionHotelera.Migrations
{
    /// <inheritdoc />
    public partial class Facturacion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Factura",
                columns: table => new
                {
                    IdFactura = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NumeroFactura = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IdEstadia = table.Column<int>(type: "int", nullable: false),
                    FechaEmision = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Noches = table.Column<int>(type: "int", nullable: false),
                    TarifaNoche = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    SubtotalHospedaje = table.Column<decimal>(type: "decimal(12,2)", nullable: false),
                    SubtotalConsumos = table.Column<decimal>(type: "decimal(12,2)", nullable: false),
                    Impuesto = table.Column<decimal>(type: "decimal(12,2)", nullable: false),
                    Total = table.Column<decimal>(type: "decimal(12,2)", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IdUsuarioEmision = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Factura", x => x.IdFactura);
                    table.CheckConstraint("CK_Factura_Estado", "[Estado] IN ('Pendiente', 'Pagada')");
                    table.ForeignKey(
                        name: "FK_Factura_Estadia_IdEstadia",
                        column: x => x.IdEstadia,
                        principalTable: "Estadia",
                        principalColumn: "IdEstadia",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Factura_Usuario_IdUsuarioEmision",
                        column: x => x.IdUsuarioEmision,
                        principalTable: "Usuario",
                        principalColumn: "IdUsuario",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Pago",
                columns: table => new
                {
                    IdPago = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdFactura = table.Column<int>(type: "int", nullable: false),
                    Monto = table.Column<decimal>(type: "decimal(12,2)", nullable: false),
                    Metodo = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Referencia = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: true),
                    Fecha = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IdUsuarioRegistro = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Pago", x => x.IdPago);
                    table.CheckConstraint("CK_Pago_Monto", "[Monto] > 0");
                    table.ForeignKey(
                        name: "FK_Pago_Factura_IdFactura",
                        column: x => x.IdFactura,
                        principalTable: "Factura",
                        principalColumn: "IdFactura",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Pago_Usuario_IdUsuarioRegistro",
                        column: x => x.IdUsuarioRegistro,
                        principalTable: "Usuario",
                        principalColumn: "IdUsuario",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Factura_IdEstadia",
                table: "Factura",
                column: "IdEstadia",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Factura_IdUsuarioEmision",
                table: "Factura",
                column: "IdUsuarioEmision");

            migrationBuilder.CreateIndex(
                name: "IX_Factura_NumeroFactura",
                table: "Factura",
                column: "NumeroFactura",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Pago_IdFactura",
                table: "Pago",
                column: "IdFactura");

            migrationBuilder.CreateIndex(
                name: "IX_Pago_IdUsuarioRegistro",
                table: "Pago",
                column: "IdUsuarioRegistro");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Pago");

            migrationBuilder.DropTable(
                name: "Factura");
        }
    }
}
