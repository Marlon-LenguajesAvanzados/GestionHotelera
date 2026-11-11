using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 

namespace GestionHotelera.Migrations
{
    
    public partial class Habitaciones : Migration
    {
       
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Habitacion",
                columns: table => new
                {
                    IdHabitacion = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Numero = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                    Piso = table.Column<int>(type: "int", nullable: false),
                    IdTipoHabitacion = table.Column<int>(type: "int", nullable: false),
                    Estado = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    Observaciones = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Habitacion", x => x.IdHabitacion);
                    table.CheckConstraint("CK_Habitacion_Estado", "[Estado] IN ('Disponible', 'Ocupada', 'Limpieza', 'Mantenimiento')");
                    table.ForeignKey(
                        name: "FK_Habitacion_TipoHabitacion_IdTipoHabitacion",
                        column: x => x.IdTipoHabitacion,
                        principalTable: "TipoHabitacion",
                        principalColumn: "IdTipoHabitacion",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Habitacion",
                columns: new[] { "IdHabitacion", "Activo", "Estado", "IdTipoHabitacion", "Numero", "Observaciones", "Piso" },
                values: new object[,]
                {
                    { 1, true, "Disponible", 1, "101", null, 1 },
                    { 2, true, "Disponible", 1, "102", null, 1 },
                    { 3, true, "Disponible", 2, "103", null, 1 },
                    { 4, true, "Limpieza", 2, "104", null, 1 },
                    { 5, true, "Disponible", 2, "201", null, 2 },
                    { 6, true, "Mantenimiento", 2, "202", "Reparación del aire acondicionado", 2 },
                    { 7, true, "Disponible", 3, "203", null, 2 },
                    { 8, true, "Disponible", 3, "204", null, 2 },
                    { 9, true, "Disponible", 4, "301", null, 3 },
                    { 10, true, "Disponible", 4, "302", null, 3 },
                    { 11, true, "Disponible", 3, "303", null, 3 }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Habitacion_IdTipoHabitacion",
                table: "Habitacion",
                column: "IdTipoHabitacion");

            migrationBuilder.CreateIndex(
                name: "IX_Habitacion_Numero",
                table: "Habitacion",
                column: "Numero",
                unique: true);
        }

        
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Habitacion");
        }
    }
}
