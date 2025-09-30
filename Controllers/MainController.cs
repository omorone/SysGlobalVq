using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using WebApplicationPlanta.Models;

namespace WebApplicationPlanta.Controllers
{
    [Authorize(Policy = "Policy_MainSystem")]
    public class MainController : Controller
    {

        protected static SystemAdminUserADModel UserAD = new();
        protected static List<SystemForUsers> SistemasDelUsuario = new();

        public IActionResult Index()
        {
            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;
            Console.WriteLine("estamos en main");
            return View();
        }

    }
}
