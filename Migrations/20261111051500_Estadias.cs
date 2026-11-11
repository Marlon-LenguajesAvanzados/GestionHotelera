using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionHotelera.Migrations
{
    /// <inheritdoc />
    public partial class Estadias : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Estadia",
                columns: table => new
                {
                    IdEstadia = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdReserva = table.Column<int>(type: "int", nullable: false),
                    FechaCheckIn = table.Column<DateTime>(type: "datetime2", nullable: false),
                    IdUsuarioCheckIn = table.Column<int>(type: "int", nullable: false),
                    FechaCheckOut = table.Column<DateTime>(type: "datetime2", nullable: true),
                    IdUsuarioCheckOut = table.Column<int>(type: "int", nullable: true),
                    Observaciones = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Estadia", x => x.IdEstadia);
                    table.CheckConstraint("CK_Estadia_Fechas", "[FechaCheckOut] IS NULL OR [FechaCheckOut] >= [FechaCheckIn]");
                    table.ForeignKey(
                        name: "FK_Estadia_Reserva_IdReserva",
                        column: x => x.IdReserva,
                        principalTable: "Reserva",
                        principalColumn: "IdReserva",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Estadia_Usuario_IdUsuarioCheckIn",
                        column: x => x.IdUsuarioCheckIn,
                        principalTable: "Usuario",
                        principalColumn: "IdUsuario",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Estadia_Usuario_IdUsuarioCheckOut",
                        column: x => x.IdUsuarioCheckOut,
                        principalTable: "Usuario",
                        principalColumn: "IdUsuario",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Estadia_IdReserva",
                table: "Estadia",
                column: "IdReserva",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Estadia_IdUsuarioCheckIn",
                table: "Estadia",
                column: "IdUsuarioCheckIn");

            migrationBuilder.CreateIndex(
                name: "IX_Estadia_IdUsuarioCheckOut",
                table: "Estadia",
                column: "IdUsuarioCheckOut");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Estadia");
        }
    }
}
