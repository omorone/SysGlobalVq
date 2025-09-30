using DNTCaptcha.Core;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text.Json;
using System.Threading.Tasks;
using WebApplicationPlanta.Models;


namespace WebApplicationPlanta.Controllers
{

    public class SystemAdminUserADAuthController : Controller
    {
  
        private SystemAdminUserADModel _User = new();
        private readonly IDNTCaptchaValidatorService _validatorService;

        public List<SystemForUsers> SistemasDelUsuario = new();
        protected static SystemAdminUserADModel UserAD = new();

        public SystemAdminUserADAuthController(IDNTCaptchaValidatorService validatorService)
        {
            _validatorService = validatorService;
         
        }

        public IActionResult Index()
        {
            ViewBag.Mensaje = "";
            return View();
        }


        [HttpPost("9f9190a6-2d05-406c-a92a-ea964764eb8b")]
        [ValidateAntiForgeryToken]
        [ValidateDNTCaptcha(ErrorMessage = "Favor, ingrese el captcha correcto")]
        public async Task<IActionResult> AuthValidate([FromForm] SystemAdminUserADAuthViewModel data)
        {
            ViewBag.Mensaje = "";
         
            if (ModelState.IsValid)
            {
                string username = data.Username;
                string password = data.Password;

                // Autenticación contra AD
                SystemAdminUserADController _userAuthAD = new();

                //_User = _userAuthAD.GetUser(username, password);

                _User.Run = "25819535-3";
                _User.FullName = "Oscar Eduardo Moron Espinoza";
                

                if (null != _User.Run)
                {
                    var options = new JsonSerializerOptions { WriteIndented = false };

                    var claims = new List<Claim>();

                    claims = new List<Claim>{
                                new Claim(ClaimTypes.UserData,JsonSerializer.Serialize(_User, options)),
                                new Claim(ClaimTypes.Role,"Role_MainSystem"),
                    };


                    SystemAdminUsersModel obj = new();

                    string json = obj.VQspSystemAdminUsersPermissionByRun(_User.Run);

                    claims.Add(new Claim("us3rsyst3ms", json));

                    SistemasDelUsuario = JsonSerializer.Deserialize<List<SystemForUsers>>(json);

                    foreach (var role in SistemasDelUsuario)
                    {
                        claims.Add(new Claim(ClaimTypes.Role, role.Value));
                        foreach (var user in role.Modules)
                        {
                            claims.Add(new Claim(ClaimTypes.Role, user.Value));
                        }
                    }

                    var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                    var authProperties = new AuthenticationProperties
                    {
                        IsPersistent = true,
                        ExpiresUtc = DateTimeOffset.UtcNow.AddHours(8) // Tiempo de expiración de la cookie
                    };

                    await HttpContext.SignInAsync(
                        CookieAuthenticationDefaults.AuthenticationScheme,
                        new ClaimsPrincipal(claimsIdentity),
                        authProperties);

                    UtilController.AddUserLog(_User, "inicio de sesión");
                    return RedirectToAction("Index", "Main");

                }
                else
                {
                    // usuario no existe en AD
                    ViewBag.Mensaje = "Usuario o Contraseña Incorrecta.";
                }

            }
            else
            {
                ViewBag.Mensaje = "";
                Console.WriteLine("Mensaje" + ViewBag.Mensaje);
            }

            return View("Index");
        }

        [HttpGet("2b92d6a0-e7c3-4438-9cce-453fce838ccc")]
        public IActionResult Denied()
        {
            ViewBag.Mensaje = "";
            return View();
        }

        [HttpGet("/Error")]
        public IActionResult Error()
        {
            ViewBag.Mensaje = "";
            return View();
        }
        
        [HttpGet("6265c7f0-c8e1-4eba-8faf-217cf57d44d4")]
        public IActionResult Logout()
        {
            var user = HttpContext.User;
            UserAD = UserService.GetUserDataAsync(user);
            UtilController.AddUserLog(UserAD, "término de sesión");
            HttpContext.SignOutAsync();
            return RedirectToAction("Index", "SystemAdminUserADAuth");
        }
        
    }

}
