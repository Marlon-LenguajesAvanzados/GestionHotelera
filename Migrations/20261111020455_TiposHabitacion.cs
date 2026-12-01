using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GestionHotelera.Migrations
{
    /// <inheritdoc />
    public partial class TiposHabitacion : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "TipoHabitacion",
                columns: table => new
                {
                    IdTipoHabitacion = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Capacidad = table.Column<int>(type: "int", nullable: false),
                    TarifaNoche = table.Column<decimal>(type: "decimal(10,2)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoHabitacion", x => x.IdTipoHabitacion);
                });

            migrationBuilder.InsertData(
                table: "TipoHabitacion",
                columns: new[] { "IdTipoHabitacion", "Capacidad", "Descripcion", "Nombre", "TarifaNoche" },
                values: new object[,]
                {
                    { 1, 1, "Una cama individual, ideal para viajeros solos", "Sencilla", 35000m },
                    { 2, 2, "Dos camas individuales o una cama queen", "Doble", 55000m },
                    { 3, 4, "Dos camas queen y sofá cama", "Familiar", 85000m },
                    { 4, 2, "Cama king, sala y jacuzzi con vista a la montaña", "Suite", 120000m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_TipoHabitacion_Nombre",
                table: "TipoHabitacion",
                column: "Nombre",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "TipoHabitacion");
        }
    }
}
