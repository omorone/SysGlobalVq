
using System;
using Microsoft.Extensions.Configuration;


namespace WebApplicationPlanta.Controllers
{
    public class SystemAdminUserADAuthConfigController
    {

        private static readonly IConfigurationRoot configuration = new ConfigurationBuilder().AddJsonFile("Config/appadminuseradsettings.json").Build();

        protected static readonly string domain = configuration["AdDomain"];
        protected static readonly string path = configuration["AdPath"];

    }

}

