namespace GestionHotelera.Helpers
{
    public static class EstadosReserva
    {
        public const string Confirmada = "Confirmada";
        public const string EnCurso = "EnCurso";
        public const string Finalizada = "Finalizada";
        public const string Cancelada = "Cancelada";

        public static readonly string[] Todos = { Confirmada, EnCurso, Finalizada, Cancelada };

        public static readonly string[] Activas = { Confirmada, EnCurso };

        public static string Texto(string estado)
        {
            return estado == EnCurso ? "En curso" : estado;
        }

        public static string ClaseCss(string estado)
        {
            return "reserva-" + estado.ToLowerInvariant();
        }
    }
}