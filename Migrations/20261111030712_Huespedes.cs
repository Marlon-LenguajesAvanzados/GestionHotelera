using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GestionHotelera.Migrations
{
    /// <inheritdoc />
    public partial class Huespedes : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Huesped",
                columns: table => new
                {
                    IdHuesped = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TipoIdentificacion = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Identificacion = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Apellidos = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Telefono = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: true),
                    Correo = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: true),
                    Nacionalidad = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: true),
                    FechaRegistro = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Huesped", x => x.IdHuesped);
                    table.CheckConstraint("CK_Huesped_TipoIdentificacion", "[TipoIdentificacion] IN (N'Cédula', N'Pasaporte', N'DIMEX')");
                });

            migrationBuilder.InsertData(
                table: "Huesped",
                columns: new[] { "IdHuesped", "Activo", "Apellidos", "Correo", "FechaRegistro", "Identificacion", "Nacionalidad", "Nombre", "Telefono", "TipoIdentificacion" },
                values: new object[,]
                {
                    { 1, true, "Mora Solís", "ana.mora@correo.com", new DateTime(2026, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "112340567", "Costarricense", "Ana Lucía", "8888-1234", "Cédula" },
                    { 2, true, "Carter", "john.carter@correo.com", new DateTime(2026, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "X1234567", "Estadounidense", "John", "+1 305 555 0142", "Pasaporte" },
                    { 3, true, "Rojas Pérez", "valentina.rojas@correo.com", new DateTime(2026, 11, 10, 0, 0, 0, 0, DateTimeKind.Unspecified), "155812345678", "Colombiana", "Valentina", "7012-3456", "DIMEX" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Huesped_Identificacion",
                table: "Huesped",
                column: "Identificacion",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Huesped");
        }
    }
}
