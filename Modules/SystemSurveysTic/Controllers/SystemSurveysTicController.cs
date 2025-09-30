using Microsoft.AspNetCore.Mvc;

using System;
using System.Dynamic;
using WebApplicationPlanta.Models;
using System.Collections.Generic;
using System.Security.Cryptography;
using Microsoft.AspNetCore.Authorization;
using static WebApplicationPlanta.Models.SystemSurveysTicModel;
using System.Text.Json;

using System.Data;


namespace WebApplicationPlanta.Controllers
{
    public class SystemSurveysTicController : Controller
    {

        private static string _token;
        private static SystemAdminUserADModel _User = new();
        private List<SystemAdminUserADModel> _Users = new();

        protected static SystemAdminUserADModel UserAD = new();
        protected static List<SystemForUsers> SistemasDelUsuario = new();

        // <summary>
        // Index del módulo
        // </summary>

        [Authorize(Policy = "Policy_SystemSurveysTic")]
        [HttpGet("f7ee0023-f2f9-4d5d-82b9-dd0b38c17a03")]
        public IActionResult Index()
        {
            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

            return View();

        }

        // <summary>
        // HU01 - Encuestas pendientes del usuario
        // </summary>
        [Authorize(Policy = "Policy_SystemSurveysTic")]
        [HttpGet("149ecbb0-80a8-47a0-86a4-ec4aea788883")]
        public IActionResult SystemSurveysTic()
        {

            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

            SystemSurveysTicModel obj = new();

            List<VQtbSystemSurveyTicTicket> ListaDeTicketPendientes = obj.SystemSurveysTicPendingForUser(UserAD.Email);

            ViewBag._dimensiones = SystemSurveysTicModel.SurveysTicDimensionsAvailables;

            ViewBag.ListaDeTicketPendientes = ListaDeTicketPendientes;

            return View();

        }
        
        // <summary>
        // HU01.1 - Encuestas pendientes del usuario guardar
        // <summary>
        [Authorize(Policy = "Policy_SystemSurveysTic")]
        [HttpPost("3eef6362-ee43-4d61-a618-d6958ee679a4")]
        public string SystemSurveysTicAdd(string jsonSurvey)
        {
            dynamic respuesta = new ExpandoObject();
            respuesta.estado = "error";
            respuesta.msg = "Contacte con el administrador del sistema";
           
            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

            dynamic dynData = JsonSerializer.Deserialize<List<ExpandoObject>>(jsonSurvey);

            var dataTable = new DataTable();

            dataTable.Columns.Add("ticketId");
            dataTable.Columns.Add("ticketSurveyResponseSolutionId");
            dataTable.Columns.Add("ticketSurveyResponseSolutionName");
            dataTable.Columns.Add("ticketSurveyResponseTimeId");
            dataTable.Columns.Add("ticketSurveyResponseTimeName");
            dataTable.Columns.Add("ticketSurveyResponseComment");
            dataTable.Columns.Add("ticketSurveyResponseCenterCost");


            foreach (var s in dynData)
            {
                var dataRow = dataTable.NewRow();

                dataRow[0] = s.ticket;
                dataRow[1] = s.calidad;
                dataRow[2] = SurveysTicDimensionsAvailables.Find(x => x.Key == s.calidad.GetString()).Description;
                dataRow[3] = s.tiempo;
                dataRow[4] = SurveysTicDimensionsAvailables.Find(x => x.Key == s.tiempo.GetString()).Description;
                dataRow[5] = s.comentario;
                dataRow[6] = UserAD.CenterCost;

                dataTable.Rows.Add(dataRow);

            }

            // Enviamos al Modelo
            if (dataTable.Rows.Count > 0)
            {
                SystemSurveysTicModel.VQBulkSystemSurveyTicUploadSurveysTic(dataTable);
                respuesta.msg = "Encuestas registradas";
            }

            return (string)JsonSerializer.Serialize(respuesta);

        }
        
        // <summary>
        // HU02 - Encuestas pendientes del usuario recibidas por correo y enlace
        // <summary>
        [HttpGet("c6dbadf2-b3a9-4f49-b177-6656f89b57f5/{codigo?}")]
        public IActionResult SystemSurveysTicDecryptCode(string codigo)
        {

            //Console.WriteLine($"codigo : {codigo}");
            if (string.IsNullOrEmpty(codigo))
            {
                return RedirectToAction("Auth", "SystemAdminUserADAuth");
            }

            ViewBag._lista = new List<string>();


            var obj = new SystemSurveysTicModel();

            _User = obj.SystemSurveysTicDecryptCode(codigo);


            if (_User?.FullName?.Length > 0)
            {
                Console.WriteLine($"{_User.FullName} - {_User.Email}");

                List<VQtbSystemSurveyTicTicket> ListaDeTicketPendientes = obj.SystemSurveysTicPendingForUser(_User.Email);

                ViewBag._dimensiones = SystemSurveysTicModel.SurveysTicDimensionsAvailables;

                ViewBag.ListaDeTicketPendientes = ListaDeTicketPendientes;

                GenerateToken();

            }

            return View();
        }

        public static void GenerateToken()
        {

            // generar una cadena aleatoria para el token
            byte[] tokenBytes = new byte[32];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(tokenBytes);
            }
            // convertir la cadena aleatoria en una cadena hexadecimal
            _token = BitConverter.ToString(tokenBytes).Replace("-", "").ToLower();

        }


        [HttpPost("6964ed39-ddb2-4ebb-8c38-be2734fbd5ba")]
        public string SystemSurveysTicAddWithDecryptCode(string jsonSurvey)
        {


            dynamic respuesta = new ExpandoObject();
            respuesta.estado = "error";
            respuesta.msg = "Contacte con el administrador del sistema";



            if (_token.Length == 0)
            {
                respuesta.msg = "token no es valido";
                return (string)JsonSerializer.Serialize(respuesta);
            }

            dynamic dynData = JsonSerializer.Deserialize<List<ExpandoObject>>(jsonSurvey);

            dynamic dataX = new ExpandoObject();

            dataX.matriz = dynData;
            _Users = SystemAdminUserADController.GetUsers();

            SystemAdminUserADModel humanuser = _Users.Find(x => x.Email == _User.Email);

            if (null == humanuser)
            { // no es humano, 
                humanuser = _User;
            }

            var dataTable = new DataTable();

            dataTable.Columns.Add("ticketId");
            dataTable.Columns.Add("ticketSurveyResponseSolutionId");
            dataTable.Columns.Add("ticketSurveyResponseSolutionName");
            dataTable.Columns.Add("ticketSurveyResponseTimeId");
            dataTable.Columns.Add("ticketSurveyResponseTimeName");
            dataTable.Columns.Add("ticketSurveyResponseComment");
            dataTable.Columns.Add("ticketSurveyResponseCenterCost");


            foreach (var s in dynData)
            {


                var dataRow = dataTable.NewRow();

                dataRow[0] = s.ticket;
                dataRow[1] = s.calidad;
                dataRow[2] = SurveysTicDimensionsAvailables.Find(x => x.Key == s.calidad.GetString()).Description;
                dataRow[3] = s.tiempo;
                dataRow[4] = SurveysTicDimensionsAvailables.Find(x => x.Key == s.tiempo.GetString()).Description;
                dataRow[5] = s.comentario;
                dataRow[6] = humanuser.CenterCost;

                dataTable.Rows.Add(dataRow);
            }

            // Enviamos al Modelo
            if (dataTable.Rows.Count > 0)
            {
                SystemSurveysTicModel.VQBulkSystemSurveyTicUploadSurveysTic(dataTable);
                respuesta.msg = "Encuestas registradas";
            }



            return (string)JsonSerializer.Serialize(respuesta);
        }

       
    }


}
