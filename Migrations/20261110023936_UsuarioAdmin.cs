using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace GestionHotelera.Migrations
{
    /// <inheritdoc />
    public partial class UsuarioAdmin : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.InsertData(
                table: "Usuario",
                columns: new[] { "IdUsuario", "Activo", "ContrasenaHash", "Correo", "FechaCreacion", "NombreCompleto", "NombreUsuario", "UltimoAcceso" },
                values: new object[] { 1, true, "PBKDF2$100000$dtKXFaheklvnvP1dBgLsdw==$8cNuQD/N1OJVQDZ/obJ/O76xY7g3ykVaDd8UTwVmFy0=", null, new DateTime(2026, 11, 9, 0, 0, 0, 0, DateTimeKind.Unspecified), "Administrador del Sistema", "admin", null });

            migrationBuilder.InsertData(
                table: "UsuarioRol",
                columns: new[] { "IdRol", "IdUsuario" },
                values: new object[] { 1, 1 });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "UsuarioRol",
                keyColumns: new[] { "IdRol", "IdUsuario" },
                keyValues: new object[] { 1, 1 });

            migrationBuilder.DeleteData(
                table: "Usuario",
                keyColumn: "IdUsuario",
                keyValue: 1);
        }
    }
}
