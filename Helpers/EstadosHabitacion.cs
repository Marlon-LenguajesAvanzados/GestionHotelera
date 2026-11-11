namespace GestionHotelera.Helpers
{
    public static class EstadosHabitacion
    {
        public const string Disponible = "Disponible";
        public const string Ocupada = "Ocupada";
        public const string Limpieza = "Limpieza";
        public const string Mantenimiento = "Mantenimiento";

        public static readonly string[] Todos = { Disponible, Ocupada, Limpieza, Mantenimiento };

        public static readonly string[] Manuales = { Disponible, Limpieza, Mantenimiento };

        public static string ClaseCss(string estado)
        {
            return "estado-" + estado.ToLowerInvariant();
        }
    }
}