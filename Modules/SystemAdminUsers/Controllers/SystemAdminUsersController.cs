using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR.Protocol;

using Newtonsoft.Json.Converters;
using System;
using System.Collections.Generic;
using System.Dynamic;
using System.Linq;
using System.Text.Encodings.Web;
using System.Text.Json;
using WebApplicationPlanta.Models;

namespace WebApplicationPlanta.Controllers
{
    [Authorize(Policy = "Policy_SystemAdminUsers")]
    public class SystemAdminUsersController : Controller
    {
        private List<SystemAdminUserADModel> _Users = new();
        protected static SystemAdminUserADModel UserAD = new();
        protected static List<SystemForUsers> SistemasDelUsuario = new();

        [HttpGet("f52c5822-af5b-469a-b651-9f5a50648117")]
        public IActionResult Index()
        {

            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

            return View();
        }

        [Authorize(Policy = "Policy_SystemAdminUsersPermissions")]
        [HttpGet("4412a23b-9e13-4442-9ad1-97375c6931b1")]
        public IActionResult SystemAdminUsersPermissions()
        {

            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

            List<SystemAdminUserADModel> _us = SystemAdminUserADController.GetUsers();
            List<SystemForUsers> _uss =  SystemAdminUsersModel.SystemsAvailables;

            ViewBag.SystemAvailables = _uss;
            ViewBag.Users = _us;

            return View();

        }

        [Authorize(Policy = "Policy_SystemAdminUsersPermissions")]
        [HttpGet("3dec373c-854e-4584-b375-ab5cd7cdcd6b")]
        public string SystemAdminUsersPermissionGet(string recurso)
        {
            dynamic respuesta = new ExpandoObject();
            respuesta.estado = "error";
            respuesta.msg = "Contacte con el administrador del sistema";
            try
            {
                var options = new JsonSerializerOptions { WriteIndented = false };
                var rr = AesEncryption.Decrypt(recurso);
                SystemAdminUserADModel dynData = JsonSerializer.Deserialize<SystemAdminUserADModel>(rr);

                SystemAdminUsersModel obj = new();
                string json = obj.VQspSystemAdminUsersPermissionByRun(dynData.Run);

                // Console.WriteLine(json);

                if (json.Length > 0)
                {
                    respuesta.estado = "ok";
                }
                else
                {
                    json = "[]";
                }

                respuesta.msg = json;

            }
            catch (Exception e)
            {
                Console.WriteLine(e.StackTrace);
            }

            return (string)JsonSerializer.Serialize(respuesta);

        }

        [Authorize(Policy = "Policy_SystemAdminUsersPermissions")]
        [HttpPost("ec77ff69-1940-4869-be81-e79baf7edfae")]
        public string SystemAdminUsersPermissionsAdd(string recurso)
        {
            dynamic respuesta = new ExpandoObject();
            respuesta.estado = "error";
            respuesta.msg = "Contacte con el administrador del sistema";

           
                var user = HttpContext.User;
                UserAD = UserService.GetUserDataAsync(user);
                //Console.WriteLine($"UserAD en add : {UserAD}");
                dynamic dynData = JsonSerializer.Deserialize<ExpandoObject>(recurso);
                var rrr = dynData.usuario;
                var rr = AesEncryption.Decrypt(rrr.ToString());
             
                dynData.usuario = JsonSerializer.Deserialize<SystemAdminUserADModel>(rr);
                dynData.user = UserAD;
                dynData.uuid = Guid.NewGuid().ToString();
                dynData.timeStamp = DateTime.Now.ToString();
                var options = new JsonSerializerOptions { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };
                string json = JsonSerializer.Serialize(dynData, options);

                SystemAdminUsersModel obM = new SystemAdminUsersModel();
                if (1 == obM.VQspSystemAdminUsersPermissionAdd(json))
                {
                    respuesta.estado = "ok";
                    respuesta.msg = "Datos Almacenados";
                }

            return (string)JsonSerializer.Serialize(respuesta);

        }

        [Authorize(Policy = "Policy_SystemAdminUsersAD")]
        [HttpGet("a03575d9-678c-44a3-8e1f-4e03b8eb9956")]
        public IActionResult SystemAdminUsersAD()
        {
            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

            List<SystemAdminUserADModel> _us = null; //SystemAdminUserADController.GetUsers();
            ViewBag.Users = _us;

            return View();
        }

    }

}
