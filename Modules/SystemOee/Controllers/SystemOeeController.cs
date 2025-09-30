using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Text.Encodings.Web;
using System.Text.Json;

using WebApplicationPlanta.Models;
using static WebApplicationPlanta.Models.SystemOeeSecondaryPlantModel;


namespace WebApplicationPlanta.Controllers
{
    public class SystemOeeController : Controller
    {
        static readonly DateTime DateNow = DateTime.Now;
        protected static SystemAdminUserADModel UserAD = new();
        protected static List<SystemForUsers> SistemasDelUsuario = new();

        // oee
        [Authorize(Policy = "Policy_SystemOee")]
        [HttpGet("ad8afb46-39b8-4d24-8d53-5682193bb6d3")]
        public IActionResult Index()
        {

             var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

            return View();

        }


        /// 
        /// 
        /// SECUNDARIA
        ///
        ///

        // estándar secundaria - form
        [Authorize(Policy = "Policy_SecondaryPlantStandar")]
        [HttpGet("1a14e969-3253-4e5b-9013-1dceb19bc0bd")]
        public IActionResult SecondaryPlantStandar()
        {
            try
            {
                var user = HttpContext.User;
                UserAD = UserService.GetUserDataAsync(user);
                SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
                ViewBag.User = UserAD;
                ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

                var ParosProgramados = SystemOeeSecondaryPlantModel.ScheduledStoppages;
                var ManoObraAsociada = SystemOeeSecondaryPlantModel.AssociatedWorkforce;
                var Secciones = SystemOeeSecondaryPlantModel.Sections;
                var Turnos = SystemOeeSecondaryPlantModel.Shifts;

                ViewBag.ParosProgramados = ParosProgramados;
                ViewBag.ManoDeObraAsociada = ManoObraAsociada;
                ViewBag.Secciones = Secciones;
                ViewBag.Turnos = Turnos;

            }
            catch (Exception e)
            {
                Console.WriteLine($"Excecpión controlada {e.StackTrace}");
            }

            return View();
        }

        // estándar secundaria - add
        [Authorize(Policy = "Policy_SecondaryPlantStandar")]
        [HttpPost("a4fc9e7c-5240-41d8-8947-cced1026d8dd")]
        public string SecondaryPlantStandarAdd(string jsonEstandar)
        {
            dynamic respuesta = new ExpandoObject();
            respuesta.estado = "error";
            respuesta.msg = "Contacte con el administrador del sistema";

            try
            {
                dynamic dynData = JsonSerializer.Deserialize<ExpandoObject>(jsonEstandar);
                var user = HttpContext.User;
                UserAD = UserService.GetUserDataAsync(user);
                dynData.user = UserAD;
                dynData.uuid = Guid.NewGuid().ToString();
                dynData.timeStamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                var options = new JsonSerializerOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
                string json = JsonSerializer.Serialize(dynData, options);

                SystemOeeSecondaryPlantModel obM = new();

                if (1 == obM.VQspSystemOeeSecondaryPlantStandarAdd(json))
                {
                    respuesta.estado = "ok";
                    respuesta.msg = "Datos Almacenados";
                }

            }
            catch (Exception e)
            {
                Console.WriteLine($"Excepción capturada SystemOeeController::SecondaryPlantStandarAdd  {e.Message} {e.StackTrace}");
            }

            return (string)JsonSerializer.Serialize(respuesta);
        }

        // estándar secundaria - list
        [Authorize(Policy = "Policy_SecondaryPlantStandarList")]
        [HttpGet("cbf914fd-b6cc-4ff4-9bdf-fdd9ac5e1721")]
        public IActionResult SecondaryPlantStandarList()
        {

            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

            var Sections = SystemOeeSecondaryPlantModel.Sections;
            var Shifts = SystemOeeSecondaryPlantModel.Shifts;

            
            ViewBag.EstandaresRegistrados = null;// obj.StandarGetLastForLineAndTurn(Secciones, Turnos, "VQspSystemOeeSecondaryPlantStandarGetForLineAndTurn");
            SystemOeeSecondaryPlantModel obs = new();
            List<SystemOeeSecondaryPlantStandarModel> recipient = new();
            foreach (var seccion in Sections)
            {
                foreach (var turno in Shifts)
                {
                    //Console.WriteLine($"{seccion.Key} : {turno.Key}");
                    var str = obs.VQspSystemOeeSecondaryPlantStandarGetForLineAndShift(seccion.Key, Int16.Parse(turno.Key));
                    //Console.WriteLine($"str : {str}");

                    if (null != str)
                    {
                        if (str.Length > 0)
                        {
                            dynamic dynData = JsonSerializer.Deserialize<SystemOeeSecondaryPlantStandarModel>(str);
                            recipient.Add(dynData);
                        }
                    }
                }
            }

            ViewBag.EstandaresRegistrados = recipient;

            //Console.WriteLine($"{recipient.Count} recipients");
            //Console.WriteLine($"{JsonSerializer.Serialize(recipient[0])}");

            return View();
        }

        // oee secundaria - form
        [Authorize(Policy = "Policy_SecondaryPlantOee")]
        [HttpGet("7d8a4efa-72d6-47fd-b912-557c2ec4775b")]
        public IActionResult SecondaryPlantOee()
        {
            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

            var Secciones = SystemOeeSecondaryPlantModel.Sections;
            var Turnos = SystemOeeSecondaryPlantModel.Shifts;
            var ParosNoProgramadosParos = SystemOeeSecondaryPlantModel.UnscheduledStoppages;
            var ParosNoProgramadosMaquinas = SystemOeeSecondaryPlantModel.UnscheduledStoppagesOfMachines;

            ViewBag.Secciones = Secciones;
            ViewBag.Turnos = Turnos;
            ViewBag.ParosNoProgramadosMaquinas = ParosNoProgramadosMaquinas;
            ViewBag.ParosNoProgramadosParos = ParosNoProgramadosParos;

           
            var Sections = SystemOeeSecondaryPlantModel.Sections;
            var Shifts = SystemOeeSecondaryPlantModel.Shifts;

            
            ViewBag.EstandaresRegistrados = null;
            SystemOeeSecondaryPlantModel obs = new();
            List<SystemOeeSecondaryPlantStandarModel> recipient = new();
            foreach (var seccion in Sections)
            {
                foreach (var turno in Shifts)
                {
                    
                    var str = obs.VQspSystemOeeSecondaryPlantStandarGetForLineAndShift(seccion.Key, Int16.Parse(turno.Key));
                    

                    if (null != str)
                    {
                        if (str.Length > 0)
                        {
                            dynamic dynData = JsonSerializer.Deserialize<SystemOeeSecondaryPlantStandarModel>(str);
                            recipient.Add(dynData);
                        }
                    }
                }
            }

            ViewBag.EstandaresRegistrados = JsonSerializer.Serialize(recipient);



            return View();
        }

        // oee secundaria - add
        [Authorize(Policy = "Policy_SecondaryPlantOee")]
        [HttpPost("da7197ea-0653-417f-ae6c-0e928e2a9287")]
        public string SecondaryPlantOeeAdd(string jsonOee)
        {
            dynamic respuesta = new ExpandoObject();
            respuesta.estado = "error";
            respuesta.msg = "Contacte con el administrador del sistema";

            try
            {
                dynamic dynData = JsonSerializer.Deserialize<ExpandoObject>(jsonOee);

                dynData.user = UserAD;
                dynData.uuid = Guid.NewGuid().ToString();
                dynData.timeStamp = DateTime.Now.ToString();
                var options = new JsonSerializerOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
                string json = JsonSerializer.Serialize(dynData, options);

                //Console.WriteLine($"json : {json}");
                SystemOeeSecondaryPlantModel obM = new();

                if (1 == obM.VQspSystemOeeSecondaryPlantOeeAdd(json))
                {
                    respuesta.estado = "ok";
                    respuesta.msg = "Datos Almacenados";
                }


            }
            catch (Exception e)
            {
                Console.WriteLine($"Excepción capturada : {e.Message} {e.StackTrace}");
            }

            return (string)JsonSerializer.Serialize(respuesta);
        }

        // oee secundaria - list
        [Authorize(Policy = "Policy_SecondaryPlantOeeList")]
        [HttpGet("2a14a742-b49e-466d-ab3f-42213b68bbe6")]
        public IActionResult SecondaryPlantOeeList()
        {

            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;


            
            ViewBag.OeeRegistrados = null;

            List<VQSystemOeeSecondaryPlantOee> _oipa = new List<VQSystemOeeSecondaryPlantOee>();
            SystemOeeSecondaryPlantModel obM = new();

            _oipa = obM.VQspSystemOeeSecondaryPlantOeeList();

            if (_oipa.Count > 0)
            {
                ViewBag.OeeRegistrados = _oipa;
            }

            return View();
        }

        // oee secundaria - paros no programados list
        [Authorize(Policy = "Policy_SecondaryPlantOeeUnscheduledStoppageList")]
        [HttpGet("bd2f4702-0eae-4e27-a92a-a8af1fcc14b3")]
        public IActionResult SecondaryPlantOeeUnscheduledStoppageList()
        {

            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

            

            ViewBag.OeeRegistrados = null;
            ViewBag.ParosNoProgramados = null;

            List<VQSystemOeeSecondaryPlantOeeUnscheduledStoppage> _ospous = new List<VQSystemOeeSecondaryPlantOeeUnscheduledStoppage>();
            SystemOeeSecondaryPlantModel obM = new();

            _ospous = obM.VQspSystemOeeSecondaryPlantOeeUnscheduledStoppageList();

            if (_ospous.Count > 0)
            {
                ViewBag.ParosNoProgramados = _ospous;
            }

            return View();
        }

/*

        ///
        /// 
        /// PRIMARIA
        ///
        ///

        // estándar primaria - form
        [HttpGet("7460f6e8-1e26-49c8-a9cd-44dc5b729355")]
        public IActionResult PrimaryPlantStandar()
        {
            SesionOn = VerifySession();

            string actionName = ControllerContext.RouteData.Values["action"].ToString();
            string controllerName = ControllerContext.RouteData.Values["controller"].ToString();
            var x = ControladorPermitido(controllerName, actionName);

            if (false == SesionOn || false == x)
            {
                return RedirectToAction("Auth", "SystemAdminUserADAuth");
            }

            ViewBag.User = UserAD;

            var Secciones = SystemOeePrimaryPlantModel.Sections;
            var Turnos = SystemOeePlantModel.Shifts;
            var ParosProgramados = SystemOeePrimaryPlantModel.ScheduledStoppages;
            var ManoObraAsociada = SystemOeePrimaryPlantModel.AssociatedWorkforce;
            ViewBag.Secciones = Secciones;
            ViewBag.Turnos = Turnos;
            ViewBag.ParosProgramados = ParosProgramados;
            ViewBag.ManoDeObraAsociada = ManoObraAsociada;

            return View();
        }
        // estandar primaria - Add
        [HttpPost("0a1783fe-7e59-44d1-bb5f-77a2607ad645")]
        public string PrimaryPlantStandarAdd(string jsonEstandar)
        {
            dynamic respuesta = new ExpandoObject();
            respuesta.estado = "error";
            respuesta.msg = "Contacte con el administrador del sistema";

            try
            {
                SesionOn = VerifySession();
                string actionName = ControllerContext.RouteData.Values["action"].ToString()[..^3];
                string controllerName = ControllerContext.RouteData.Values["controller"].ToString();
                var x = ControladorPermitido(controllerName, actionName);

                if (false == SesionOn || false == x)
                {
                    respuesta.msg = "Sesíón no es valida, vuelve a ingresar";
                    return (string)JsonSerializer.Serialize(respuesta);
                }

                dynamic dynData = JsonSerializer.Deserialize<ExpandoObject>(jsonEstandar);

                dynData.user = UserAD;
                dynData.uuid = Guid.NewGuid().ToString();
                dynData.timeStamp = DateTime.Now.ToString();

                string json = JsonSerializer.Serialize(dynData);
                respuesta.ms = json;

                SystemResourceModel obj = new();
                if (1 == obj.Add(json, "VQtbSystemOeePrimaryPlantStandar"))
                {
                    respuesta.estado = "ok";
                    respuesta.msg = "Estándar almacenado";
                }
            }
            catch (Exception e)
            {
                Console.WriteLine(e.StackTrace);
            }

            return (string)JsonSerializer.Serialize(respuesta);
        }

        // estándar primaria - List
        [HttpGet("e969599b-32f5-4749-bc9c-1117f8d5e2bc")]
        public IActionResult PrimaryPlantStandarList()
        {

            SesionOn = VerifySession();

            string actionName = ControllerContext.RouteData.Values["action"].ToString();
            string controllerName = ControllerContext.RouteData.Values["controller"].ToString();
            var x = ControladorPermitido(controllerName, actionName);

            if (false == SesionOn || false == x)
            {
                return RedirectToAction("Auth", "SystemAdminUserADAuth");
            }

            ViewBag.User = UserAD;

            var Secciones = SystemOeePrimaryPlantModel.Sections;

            var Turnos = SystemOeePlantModel.Shifts;

            SystemOeePlantModel obj = new();

            ViewBag.EstandaresRegistrados = obj.StandarGetLastForLineAndTurn(Secciones, Turnos, "VQspSystemOeePrimaryPlantStandarGetForLineAndTurn");


            return View();


        }
        // oee primaria - form
        [HttpGet("250853c7-b8f9-49c0-b7c8-add949ca9ec2")]
        public IActionResult PrimaryPlantOee()
        {

            SesionOn = VerifySession();

            string actionName = ControllerContext.RouteData.Values["action"].ToString();
            string controllerName = ControllerContext.RouteData.Values["controller"].ToString();
            var x = ControladorPermitido(controllerName, actionName);

            if (false == SesionOn || false == x)
            {
                return RedirectToAction("Auth", "SystemAdminUserADAuth");
            }

            ViewBag.User = UserAD;

            var Secciones = SystemOeePrimaryPlantModel.Sections;
            var Turnos = SystemOeePlantModel.Shifts;
            var ParosNoProgramadosParos = SystemOeePrimaryPlantModel.UnscheduledStoppages;
            var ParosNoProgramadosMaquinas = SystemOeePrimaryPlantModel.UnscheduledStoppagesOfMachines;


            ViewBag.Secciones = Secciones;
            ViewBag.Turnos = Turnos;
            ViewBag.ParosNoProgramadosMaquinas = ParosNoProgramadosMaquinas;
            ViewBag.ParosNoProgramadosParos = ParosNoProgramadosParos;

            SystemOeePlantModel obj = new();

            ViewBag.EstandaresRegistrados = null;

            var EstandarRegistrados = obj.StandarGetLastForLineAndTurn(Secciones, Turnos, "VQspSystemOeePrimaryPlantStandarGetForLineAndTurn");
            ViewBag.EstandaresRegistrados = null;

            if (EstandarRegistrados != null)
            {
                ViewBag.EstandaresRegistrados = JsonSerializer.Serialize(EstandarRegistrados);
            }



            return View();
        }
        // oee primaria - Add
        [HttpPost("ffd23b3c-5edb-4df3-917e-893a31d2e7f3")]
        public string PrimaryPlantOeeAdd(string jsonOee)
        {
            SesionOn = VerifySession();
            dynamic respuesta = new ExpandoObject();
            respuesta.estado = "error";
            respuesta.msg = "Contacte con el administrador del sistema";

            try
            {
                string actionName = ControllerContext.RouteData.Values["action"].ToString()[..^3];
                string controllerName = ControllerContext.RouteData.Values["controller"].ToString();
                var x = ControladorPermitido(controllerName, actionName);

                if (false == SesionOn || false == x)
                {
                    respuesta.msg = "Sesíón no es valida, vuelve a ingresar";
                    return (string)JsonSerializer.Serialize(respuesta);
                }

                dynamic dynData = JsonSerializer.Deserialize<ExpandoObject>(jsonOee);

                dynData.user = UserAD;
                dynData.uuid = Guid.NewGuid().ToString();
                dynData.timeStamp = DateTime.Now.ToString();

                string json = JsonSerializer.Serialize(dynData);
                SystemResourceModel obj = new();

                if (1 == obj.Add(json, "VQtbSystemOeePrimaryPlantOee"))
                {
                    respuesta.estado = "ok";
                    respuesta.msg = "OEE almacenado";
                }

            }
            catch (Exception e)
            {
                Console.WriteLine(e.StackTrace);
            }

            return (string)JsonSerializer.Serialize(respuesta);
        }
        // oee primaria - list
        [HttpGet("2389c5a8-a68f-4a0d-bea8-bae8a3bb5633")]
        public IActionResult PrimaryPlantOeeList()
        {

            SesionOn = VerifySession();
            string actionName = ControllerContext.RouteData.Values["action"].ToString();
            string controllerName = ControllerContext.RouteData.Values["controller"].ToString();
            var x = ControladorPermitido(controllerName, actionName);

            if (false == SesionOn || false == x)
            {
                return RedirectToAction("Auth", "SystemAdminUserADAuth");
            }

            ViewBag.User = UserAD;

            SystemResourceModel obj = new();

            var varia = obj.Get("VQspSystemOeePrimaryPlantOeeList");

            ViewBag.OeeRegistrados = null;

            if (varia != null)
            {
                dynamic dynData = JsonSerializer.Deserialize<List<ExpandoObject>>(varia);
                ViewBag.OeeRegistrados = dynData;
            }

            return View();

        }
        // oee primaria - paron no programados list 
        [HttpGet("cb163ade-057d-4ba9-8a71-ed0b590d595d")]
        public IActionResult PrimaryPlantOeeUnscheduledStoppageList()
        {

            SesionOn = VerifySession();

            string actionName = ControllerContext.RouteData.Values["action"].ToString();
            string controllerName = ControllerContext.RouteData.Values["controller"].ToString();
            var x = ControladorPermitido(controllerName, actionName);

            if (false == SesionOn || false == x)
            {
                return RedirectToAction("Auth", "SystemAdminUserADAuth");
            }

            ViewBag.User = UserAD;

            SystemResourceModel obj = new();

            var vari = obj.Get("VQspSystemOeePrimaryPlantOeeUnscheduledStoppageList");
            ViewBag.OeeRegistrados = null;

            if (vari != null)
            {
                dynamic dynData = JsonSerializer.Deserialize<List<ExpandoObject>>(vari);
                ViewBag.OeeRegistrados = dynData;
            }

            return View();
        }


*/


    }
}
