using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GestionHotelera.Migrations
{
    /// <inheritdoc />
    public partial class PermisosPorRol : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "OpcionMenu",
                columns: table => new
                {
                    IdOpcionMenu = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Modulo = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Nombre = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Controlador = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Accion = table.Column<string>(type: "nvarchar(60)", maxLength: 60, nullable: false),
                    Orden = table.Column<int>(type: "int", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OpcionMenu", x => x.IdOpcionMenu);
                });

            migrationBuilder.CreateTable(
                name: "RolOpcionMenu",
                columns: table => new
                {
                    IdRol = table.Column<int>(type: "int", nullable: false),
                    IdOpcionMenu = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RolOpcionMenu", x => new { x.IdRol, x.IdOpcionMenu });
                    table.ForeignKey(
                        name: "FK_RolOpcionMenu_OpcionMenu_IdOpcionMenu",
                        column: x => x.IdOpcionMenu,
                        principalTable: "OpcionMenu",
                        principalColumn: "IdOpcionMenu",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_RolOpcionMenu_Rol_IdRol",
                        column: x => x.IdRol,
                        principalTable: "Rol",
                        principalColumn: "IdRol",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "OpcionMenu",
                columns: new[] { "IdOpcionMenu", "Accion", "Activo", "Controlador", "Modulo", "Nombre", "Orden" },
                values: new object[,]
                {
                    { 1, "Index", true, "Usuarios", "Seguridad", "Usuarios", 1 },
                    { 2, "Index", true, "Roles", "Seguridad", "Roles", 2 },
                    { 3, "Index", true, "TiposHabitacion", "Habitaciones", "Tipos de habitación", 3 },
                    { 4, "Index", true, "Habitaciones", "Habitaciones", "Habitaciones", 4 },
                    { 5, "Disponibilidad", true, "Reservas", "Reservas", "Disponibilidad", 5 },
                    { 6, "Index", true, "Reservas", "Reservas", "Reservas", 6 },
                    { 7, "Index", true, "Estadias", "Reservas", "Check-in / Check-out", 7 },
                    { 8, "Index", true, "Huespedes", "Huéspedes", "Huéspedes", 8 },
                    { 9, "Index", true, "Consumos", "Huéspedes", "Consumos", 9 },
                    { 10, "Index", true, "Servicios", "Facturación", "Servicios", 10 },
                    { 11, "Index", true, "Facturas", "Facturación", "Facturas", 11 },
                    { 12, "Index", true, "Pagos", "Facturación", "Pagos", 12 },
                    { 13, "Index", true, "Reportes", "Reportes", "Reportes", 13 },
                    { 14, "Index", true, "Dashboard", "Reportes", "Dashboard", 14 }
                });

            migrationBuilder.InsertData(
                table: "RolOpcionMenu",
                columns: new[] { "IdOpcionMenu", "IdRol" },
                values: new object[,]
                {
                    { 4, 2 },
                    { 5, 2 },
                    { 6, 2 },
                    { 7, 2 },
                    { 8, 2 },
                    { 9, 2 },
                    { 14, 2 },
                    { 11, 3 },
                    { 12, 3 },
                    { 13, 3 },
                    { 14, 3 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_OpcionMenu_Controlador_Accion",
                table: "OpcionMenu",
                columns: new[] { "Controlador", "Accion" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_RolOpcionMenu_IdOpcionMenu",
                table: "RolOpcionMenu",
                column: "IdOpcionMenu");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "RolOpcionMenu");

            migrationBuilder.DropTable(
                name: "OpcionMenu");
        }
    }
}
