
using Microsoft.Extensions.Configuration;
using WebApplicationPlanta.Models;

namespace WebApplicationPlanta.SystemConfig
{
    public  class SystemTrazaConfig
    {

        public static readonly IConfigurationRoot Configuration = new ConfigurationBuilder().AddJsonFile("Config/apptrazasettings.json").Build();

        public static readonly SystemForUsers System = new()
        {
           Key="daceaa79-316f-49e4-8f27-e2626746102a",
                Value="SystemTraza",
                Description="Sistema de Trazabilidad",
                Modules = []
        };
    }
}
