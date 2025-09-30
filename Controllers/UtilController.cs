using System;
using System.Dynamic;
using System.Net;
using System.Net.Sockets;
using Newtonsoft.Json;
using WebApplicationPlanta.Models;

namespace WebApplicationPlanta.Controllers
{

    public class UtilController
    {
        public static string getIP()
        {
            var host = Dns.GetHostEntry(Dns.GetHostName());
            string _ip = "";
            foreach (var ip in host.AddressList)
            {
                if (ip.AddressFamily == AddressFamily.InterNetwork)
                {
                    _ip = ip.ToString();
                }
            }
            return _ip;
        }

        public static void AddUserLog(SystemAdminUserADModel _user, string _action)
        {

            dynamic dynData = new ExpandoObject();

            dynData.user = _user;
            dynData.actividad = _action;
            dynData.uuid = Guid.NewGuid().ToString();
            dynData.timeStamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
            dynData.ip = UtilController.getIP();
            string json = JsonConvert.SerializeObject(dynData);
            SystemAdminUsersModel obM = new SystemAdminUsersModel();
            if (1 == obM.VQspSystemAdminUsersAuthLogAdd(json))
            {
                //    respuesta.estado = "ok";
                //    respuesta.msg = "Datos Almacenados";
            }
        }
    }
}