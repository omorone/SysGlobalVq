
using Microsoft.Extensions.Configuration;
using WebApplicationPlanta.Models;

namespace WebApplicationPlanta.SystemConfig
{
    public class SystemComexConfig
    {

        public static readonly IConfigurationRoot Configuration = new ConfigurationBuilder().AddJsonFile("Config/appcomexsettings.json").Build();

        public static readonly SystemForUsers System = new()
        {
            Key = "ec2b19d7-739d-47d2-9435-0d4ff7a79764",
            Value = "SystemComex",
            Description = "Comercio Exterior",
            Modules =
                [
                    new(){Key="510a7f5d-95db-43ec-afa4-17abfe28640a",Value="SystemComexDespachosInnovaSnp",Description="Despachos Innova SNP"},
                    new(){Key="b144e12a-736f-40ae-8ef7-1b6b655d6fbe",Value="ComexMonitor",Description="Monitor COMEX"},
                    new(){Key="46b8b285-417b-486a-9f95-1461194dee44",Value="SystemComexCommercialInvoice",Description="Commercial Invoice"},

                ]
        };
    }
}
