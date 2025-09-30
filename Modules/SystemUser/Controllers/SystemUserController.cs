using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using WebApplicationPlanta.Models;
using static WebApplicationPlanta.Models.SystemAdminUsersModel;

namespace WebApplicationPlanta.Controllers
{
    [Authorize(Policy = "Policy_SystemUser")]
    public class SystemUserController : Controller
    {
         protected static SystemAdminUserADModel UserAD = new();
         protected static List<SystemForUsers> SistemasDelUsuario = new();
        
        [HttpGet("1d93d141-c42e-4e57-9ea0-8219024d28a7")]
        public  IActionResult Index()
        {
            var user = HttpContext.User;
            UserAD =  UserService.GetUserDataAsync(user);
            SistemasDelUsuario = UserService.GetUserPermissionsAsync(user);
            ViewBag.User = UserAD;
            ViewBag.SystemAvailablesForUser = SistemasDelUsuario;

            var objM = new SystemAdminUsersModel();
            List<VQSystemAdminUserAuthLog> VQSystemAdminUserAuthLog = new();
            VQSystemAdminUserAuthLog = objM.VQspSystemAdminUsersAuthLogList(UserAD.UserName);
            

            ViewBag.VQSystemAdminUserAuthLog = VQSystemAdminUserAuthLog;

            return View();
        }

    }

}
