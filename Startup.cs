using DNTCaptcha.Core;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using WebApplicationPlanta.Models;
using System.Security.Claims;


//<sumary>
// Clase principal de la aplicación
//</sumary>
namespace WebApplicationPlanta
{
    //<sumary>
    // Clase principal de la aplicación
    //</sumary>
    public class Startup
    {
        //<sumary>
        // Constructor
        //</sumary>
        public Startup(IConfiguration configuration)
        {
            Configuration = configuration;
        }

        public IConfiguration Configuration { get; }

        //<sumary>
        // Configuración de los servicios de la aplicación
        // This method gets called by the runtime. Use this method to add services to the container.
        //</sumary>
        public void ConfigureServices(IServiceCollection services)
        {

            services.AddDNTCaptcha(options =>
            options.UseCookieStorageProvider(SameSiteMode.Strict)
            .ShowThousandsSeparators(false)
            .WithEncryptionKey("060d13ac-cd6b-4823-a0b8-0504b15ce8fb") // clave para encriptar sesión
           );


            // configuramos la autenticación
            services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
            .AddCookie(options =>
            {
                /// options.Cookie.Domain = ".ventisqueros.cl"; // PASO A PRODUCTIVO
                options.Cookie.HttpOnly = true;
                // options.Cookie.SecurePolicy = Microsoft.AspNetCore.Http.CookieSecurePolicy.Always; // solo funciona con HTTPS
                options.Cookie.SameSite = Microsoft.AspNetCore.Http.SameSiteMode.Strict;
                options.Cookie.IsEssential = true;
                options.LoginPath = "/";
                options.AccessDeniedPath = "/2b92d6a0-e7c3-4438-9cce-453fce838ccc";

            });

            /**
            * configuramos las políticas de autorización
            * por cada sistema y módulo aplicamos políticas espcíficas.
            * este efoque nos permite tener un control detallado de quién puede acceder a los sistemas y módulos
            */
            services.AddAuthorization(options =>
            {

                options.AddPolicy("Policy_MainSystem", policy => policy.RequireClaim(ClaimTypes.Role, "Role_MainSystem"));
                options.AddPolicy("Policy_SystemSurveysTic", policy => policy.RequireClaim(ClaimTypes.Role, "Role_MainSystem"));
                options.AddPolicy("Policy_SystemUser", policy => policy.RequireClaim(ClaimTypes.Role, "Role_MainSystem"));
                options.AddPolicy("Policy_SystemSubastTic", policy => policy.RequireClaim(ClaimTypes.Role, "Role_MainSystem"));

                foreach (SystemForUsers system in SystemAdminUsersModel.SystemsAvailables)
                {
                    var policiyName = $"Policy_{system.Value}";
                    var roleName = $"{system.Value}";
                    options.AddPolicy(policiyName, policy => policy.RequireClaim(ClaimTypes.Role, roleName));
                    foreach (ModulesForSystem module in system.Modules)
                    {
                        policiyName = $"Policy_{module.Value}";
                        roleName = $"{module.Value}";
                        options.AddPolicy(policiyName, policy => policy.RequireClaim(ClaimTypes.Role, roleName));
                    }
                }

            });

            // otros servicios

            // ...

            services.AddControllersWithViews();
            services.AddEndpointsApiExplorer(); // necesario para swagger

            // vistas por cada controlador
            services.AddControllersWithViews().AddRazorOptions(options =>
            {
                //options.ViewLocationFormats.Clear();
                options.ViewLocationFormats.Add("/Views/Shared/{0}.cshtml");
                options.ViewLocationFormats.Add("/Views/{0}.cshtml");
                options.ViewLocationFormats.Add("/Modules/{1}/Views/Shared/{0}.cshtml");
                options.ViewLocationFormats.Add("/Modules/{1}/Views/{0}.cshtml");
            });


        }

        //<sumary>
        // Configuración del pipeline de la aplicación
        // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
        //</sumary>
        public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
        {

            if (env.IsDevelopment())
            {
                app.UseDeveloperExceptionPage();

            }
            else
            {
                app.UseExceptionHandler("/Error");
                app.UseHsts();
            }

            // Declaramos middleware para centralizar y registras las excepciones
            app.UseMiddleware<ExceptionHandlingMiddleware>();

            app.UseHttpsRedirection();
            app.UseStaticFiles();
            app.UseRouting();
            app.UseAuthentication();
            app.UseAuthorization();

            //app.UseSession();                       

            app.UseEndpoints(endpoints =>
            {
                endpoints.MapControllerRoute(
                    name: "default",
                    pattern: "{controller=SystemAdminUserADAuth}/{action=Index}/{id?}");
            });

        }
    }


}
