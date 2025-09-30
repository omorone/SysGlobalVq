using System;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.Hosting;


namespace WebApplicationPlanta
{
    //<sumary>
    // Clase principal de la aplicación
    //</sumary>
    public class Program
    {

        //<sumary>
        // Punto de entrada de la aplicación
        //</sumary>
        public static void Main(string[] args)
        {
            var webhost = CreateHostBuilder(args).Build();

            webhost.Run();
        }

        // <sumary>
        // Configuración del host
        // </sumary>
        public static IHostBuilder CreateHostBuilder(string[] args) =>
            Host.CreateDefaultBuilder(args)
                .ConfigureWebHostDefaults(webBuilder =>
                {
                    var port = Environment.GetEnvironmentVariable("PORT") ?? "5000";
                    webBuilder.UseStartup<Startup>();
                    webBuilder.UseUrls($"http://0.0.0.0{port}");
                });
    }
}
