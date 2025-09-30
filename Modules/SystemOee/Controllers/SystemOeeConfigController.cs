using Microsoft.Extensions.Configuration;


namespace WebApplicationPlanta.Controllers
{
    public class SystemOeeConfigController
    {
        
        private static readonly IConfigurationRoot configuration = new ConfigurationBuilder().AddJsonFile("Config/appoeesettings.json").Build();
         
        protected  readonly string Server = configuration["DbServer"]; 
        protected  readonly string Bd =  configuration["DbName"]; 
        protected  readonly string User = configuration["DbUser"];
        protected  readonly string Password = configuration["DbPassword"];
     
	}

}

