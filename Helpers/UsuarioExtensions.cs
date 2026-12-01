using System.Security.Claims;

namespace GestionHotelera.Helpers
{
    public static class UsuarioExtensions
    {
        public static int ObtenerIdUsuario(this ClaimsPrincipal usuario)
        {
            return int.TryParse(usuario.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : 0;
        }
    }
}
