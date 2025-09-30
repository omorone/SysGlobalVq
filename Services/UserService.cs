
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text.Json;
using WebApplicationPlanta.Models;

public class UserService
{
   
    public  static SystemAdminUserADModel GetUserDataAsync(ClaimsPrincipal user)
    {    
        var customClaimValue = user.FindFirst(ClaimTypes.UserData)?.Value;
        SystemAdminUserADModel UserAD = JsonSerializer.Deserialize<SystemAdminUserADModel>(customClaimValue);
        return UserAD;
    }

    public static List<SystemForUsers> GetUserPermissionsAsync(ClaimsPrincipal user)
    {
        var customClaimValue = user.FindFirst("us3rsyst3ms")?.Value;
        List<SystemForUsers> SistemasDelUsuario = JsonSerializer.Deserialize<List<SystemForUsers>>(customClaimValue);
        return SistemasDelUsuario;
    }

    
}