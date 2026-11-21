using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace GestionHotelera.Migrations
{
    /// <inheritdoc />
    public partial class Servicios : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Servicio",
                columns: table => new
                {
                    IdServicio = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    Categoria = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(250)", maxLength: 250, nullable: true),
                    Precio = table.Column<decimal>(type: "decimal(10,2)", nullable: false),
                    Activo = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Servicio", x => x.IdServicio);
                    table.CheckConstraint("CK_Servicio_Categoria", "[Categoria] IN (N'Restaurante', N'Bar', N'Lavandería', N'Spa', N'Transporte', N'Tours', N'Otro')");
                });

            migrationBuilder.InsertData(
                table: "Servicio",
                columns: new[] { "IdServicio", "Activo", "Categoria", "Descripcion", "Nombre", "Precio" },
                values: new object[,]
                {
                    { 1, true, "Restaurante", "Desayuno típico e internacional", "Desayuno buffet", 8500m },
                    { 2, true, "Lavandería", "Por bolsa de ropa", "Lavado y planchado", 6000m },
                    { 3, true, "Spa", null, "Masaje relajante 60 min", 35000m },
                    { 4, true, "Transporte", null, "Traslado al aeropuerto", 25000m },
                    { 5, true, "Tours", "Guiado, medio día", "Tour a la catarata", 30000m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Servicio_Nombre",
                table: "Servicio",
                column: "Nombre",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Servicio");
        }
    }
}
