using static WebApplicationPlanta.Models.SystemHcproModel;
using Microsoft.Extensions.Configuration;

namespace WebApplicationPlanta.Controllers
{
    public class SystemHcproConfigController
    {

        private static IConfigurationRoot configuration = new ConfigurationBuilder().AddJsonFile("Config/apphcprosettings.json").Build();
         
        public static readonly string Server = configuration["DbServer"]; 
        public static readonly string Bd =  configuration["DbName"]; 
        public static readonly string User = configuration["DbUser"];
        public static readonly string Password = configuration["DbPassword"];
        public static readonly string ApiKeyIngestaBioStar = configuration["ApiKeyIngestaBioStar"];
     
	    private static readonly string SystemHcproConfigUserBSApiName = configuration["BsUserName"];
        private static readonly string SystemHcproConfigUserBSApiNamePassword = configuration["BsUserPassword"];
        private static readonly string SystemHcproConfigUserBSApiNameUserId = configuration["BsUserId"];
        private static readonly string SystemHcproConfigUserBSApiNameEndPoint = configuration["BsEndPoint"];
        private static readonly string SystemHcproConfigUserGVApiNameEndPoint = configuration["GvEndPoint"];
        private static readonly string SystemHcproConfigUserGVApiToken = configuration["GvApiToken"];
        private static readonly string SystemHcproConfigUserGVApiNameEndPointCasino = configuration["GvEndPointCasino"];
        private static readonly string SystemHcproConfigUserGVApiTokenCasino = configuration["GvApiTokenCasino"];


		static public  SystemHcproConfigUserBSApi HcproUserBSApi = new()
		{
			name = SystemHcproConfigUserBSApiName,
			password = SystemHcproConfigUserBSApiNamePassword,
			user_id = SystemHcproConfigUserBSApiNameUserId,
			endpoint = SystemHcproConfigUserBSApiNameEndPoint
		};

		static public SystemHcproConfigUserGVApi HcproUserGVApi = new()
		{
			token = SystemHcproConfigUserGVApiToken,
			endpoint = SystemHcproConfigUserGVApiNameEndPoint
		};
		static public SystemHcproConfigUserGVApiCasino HcproUserGVApiCasino = new()
		{
			token = SystemHcproConfigUserGVApiTokenCasino,
			endpoint = SystemHcproConfigUserGVApiNameEndPointCasino
		};

	}
}