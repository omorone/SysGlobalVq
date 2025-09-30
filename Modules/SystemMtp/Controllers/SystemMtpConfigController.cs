using Microsoft.Extensions.Configuration;

namespace WebApplicationPlanta.Controllers
{
    //<sumary>
    // Clase de configuración de la conexión a la base de datos
    //</sumary>
    public class SystemMtpConfigController
    {
        
        private static readonly IConfigurationRoot configuration = new ConfigurationBuilder().AddJsonFile("Config/appmtpsettings.json").Build();
         
        protected static readonly string Server = configuration["DbServer"]; 
        protected static readonly string Bd =  configuration["DbName"]; 
        protected static readonly string User = configuration["DbUser"];
        protected static readonly string Password = configuration["DbPassword"];
        public static readonly string ExcelPassword = configuration["Exc3lP4ssword"];
     
	}

}

