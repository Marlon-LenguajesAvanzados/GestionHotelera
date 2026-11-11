namespace GestionHotelera.Helpers
{
    public static class TiposIdentificacion
    {
        public const string Cedula = "Cédula";
        public const string Pasaporte = "Pasaporte";
        public const string Dimex = "DIMEX";

        public static readonly string[] Todos = { Cedula, Pasaporte, Dimex };
    }
}