using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;
using CoreWCF;
using CoreWCF.Channels;
using CoreWCF.Configuration;
using CoreWCF.Description;
using GestionHotelera.Models.Data;
using GestionHotelera.Services;

namespace GestionHotelera
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            builder.Services.AddControllersWithViews(options =>
            {
                var politica = new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build();
                options.Filters.Add(new AuthorizeFilter(politica));
            });

            builder.Services.AddDbContext<ApplicationDBContext>(options =>
                options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

            builder.Services.AddScoped<PermisoService>();
            builder.Services.AddScoped<ReservaService>();

            // WCF billing service (CoreWCF): used by controllers and exposed as a SOAP endpoint.
            builder.Services.AddScoped<FacturacionService>();
            builder.Services.AddScoped<IFacturacionService>(sp => sp.GetRequiredService<FacturacionService>());
            builder.Services.AddServiceModelServices();
            builder.Services.AddServiceModelMetadata();

            builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
                .AddCookie(options =>
                {
                    options.LoginPath = "/Cuenta/Login";
                    options.LogoutPath = "/Cuenta/Logout";
                    options.AccessDeniedPath = "/Cuenta/AccesoDenegado";
                    options.ExpireTimeSpan = TimeSpan.FromHours(8);
                    options.SlidingExpiration = true;
                });

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseStatusCodePagesWithReExecute("/Home/Estado/{0}");
            app.UseHttpsRedirection();
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            // SOAP endpoint of the WCF service. WSDL: /Services/FacturacionService.svc?wsdl
            app.UseServiceModel(servicio =>
            {
                servicio.AddService<FacturacionService>();
                servicio.AddServiceEndpoint<FacturacionService, IFacturacionService>(
                    new BasicHttpBinding(BasicHttpSecurityMode.Transport), "/Services/FacturacionService.svc");
            });
            var metadatos = app.Services.GetRequiredService<ServiceMetadataBehavior>();
            metadatos.HttpsGetEnabled = true;
            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}