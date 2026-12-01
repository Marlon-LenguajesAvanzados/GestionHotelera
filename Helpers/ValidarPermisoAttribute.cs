using GestionHotelera.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace GestionHotelera.Helpers
{
    public class ValidarPermisoAttribute : TypeFilterAttribute
    {
        public ValidarPermisoAttribute() : base(typeof(ValidarPermisoFilter))
        {
        }
    }

    public class ValidarPermisoFilter : IAsyncAuthorizationFilter
    {
        private readonly PermisoService _permisoService;

        public ValidarPermisoFilter(PermisoService permisoService)
        {
            _permisoService = permisoService;
        }

        public async Task OnAuthorizationAsync(AuthorizationFilterContext context)
        {
            if (context.HttpContext.User.Identity?.IsAuthenticated != true)
                return;

            var controlador = context.RouteData.Values["controller"]?.ToString() ?? string.Empty;
            var idUsuario = context.HttpContext.User.ObtenerIdUsuario();

            if (!await _permisoService.TienePermisoAsync(idUsuario, controlador))
                context.Result = new ForbidResult();
        }
    }
}