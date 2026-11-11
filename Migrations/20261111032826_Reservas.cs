using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionHotelera.Migrations
{
    /// <inheritdoc />
    public partial class Reservas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Reserva",
                columns: table => new
                {
                    IdReserva = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    IdHuesped = table.Column<int>(type: "int", nullable: false),
                    IdHabitacion = table.Column<int>(type: "int", nullable: false),
                    FechaEntrada = table.Column<DateTime>(type: "date", nullable: false),
                    FechaSalida = table.Column<DateTime>(type: "date", nullable: false),
                    CantidadHuespedes = table.Column<int>(type: "int", nullable: false),
                    TarifaNoche = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Observaciones = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    IdUsuarioRegistro = table.Column<int>(type: "int", nullable: false),
                    FechaRegistro = table.Column<DateTime>(type: "datetime2", nullable: false),
                    MotivoCancelacion = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: true),
                    FechaCancelacion = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Reserva", x => x.IdReserva);
                    table.CheckConstraint("CK_Reserva_Estado", "[Estado] IN ('Confirmada', 'EnCurso', 'Finalizada', 'Cancelada')");
                    table.CheckConstraint("CK_Reserva_Fechas", "[FechaSalida] > [FechaEntrada]");
                    table.ForeignKey(
                        name: "FK_Reserva_Habitacion_IdHabitacion",
                        column: x => x.IdHabitacion,
                        principalTable: "Habitacion",
                        principalColumn: "IdHabitacion",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reserva_Huesped_IdHuesped",
                        column: x => x.IdHuesped,
                        principalTable: "Huesped",
                        principalColumn: "IdHuesped",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Reserva_Usuario_IdUsuarioRegistro",
                        column: x => x.IdUsuarioRegistro,
                        principalTable: "Usuario",
                        principalColumn: "IdUsuario",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Reserva_IdHabitacion_FechaEntrada_FechaSalida",
                table: "Reserva",
                columns: new[] { "IdHabitacion", "FechaEntrada", "FechaSalida" });

            migrationBuilder.CreateIndex(
                name: "IX_Reserva_IdHuesped",
                table: "Reserva",
                column: "IdHuesped");

            migrationBuilder.CreateIndex(
                name: "IX_Reserva_IdUsuarioRegistro",
                table: "Reserva",
                column: "IdUsuarioRegistro");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Reserva");
        }
    }
}
