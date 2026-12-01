using System.Globalization;

namespace GestionHotelera.Helpers
{
    public static class FormatoHelper
    {
        private static readonly CultureInfo CulturaCostaRica = new("es-CR");

        public static string Colones(decimal monto)
        {
            return monto.ToString("C0", CulturaCostaRica);
        }
    }
}