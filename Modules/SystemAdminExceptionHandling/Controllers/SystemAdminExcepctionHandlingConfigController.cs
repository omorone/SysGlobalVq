
using Microsoft.Extensions.Configuration;


namespace WebApplicationPlanta.Controllers
{
    public class SystemAdminExcepctionHandlingConfigController
    {
        
        private static readonly IConfigurationRoot configuration = new ConfigurationBuilder().AddJsonFile("Config/appadminexceptionhandlingsettings.json").Build();
         
        protected static readonly string Server = configuration["DbServer"]; 
        protected static readonly string Bd =  configuration["DbName"]; 
        protected static readonly string User = configuration["DbUser"];
        protected static readonly string Password = configuration["DbPassword"];

	}

}

