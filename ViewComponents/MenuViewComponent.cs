using GestionHotelera.Helpers;
using GestionHotelera.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestionHotelera.ViewComponents
{
    public class MenuViewComponent : ViewComponent
    {
        private readonly PermisoService _permisoService;

        public MenuViewComponent(PermisoService permisoService)
        {
            _permisoService = permisoService;
        }

        public async Task<IViewComponentResult> InvokeAsync(string vista = "Default")
        {
            var opciones = await _permisoService.ObtenerOpcionesAsync(UserClaimsPrincipal.ObtenerIdUsuario());
            return View(vista, opciones);
        }
    }
}