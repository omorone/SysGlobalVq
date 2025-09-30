

using Microsoft.Extensions.Configuration;
using WebApplicationPlanta.Models;

namespace WebApplicationPlanta.SystemConfig
{

    public class SystemHcproConfig
    {

        public static readonly IConfigurationRoot Configuration = new ConfigurationBuilder().AddJsonFile("Config/apphcprosettings.json").Build();

        public static readonly SystemForUsers System = new()
        {
            Key = "46dd86b6-5522-4f6e-9ede-d92f999b5223",
            Value = "SystemHcpro",
            Description = "HCPRO",
            Modules = []
        };

    }


}