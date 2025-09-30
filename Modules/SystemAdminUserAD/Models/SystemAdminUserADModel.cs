using Microsoft.AspNetCore.Identity;

namespace WebApplicationPlanta.Models
{
     public class SystemAdminUserADModel : IdentityUser
     {
          public string FullName { get; set; }
          public string Title { get; set; }
          public string Run { get; set; }
          public string Department { get; set; }
          public string CenterCost { get; set; }
          public string BirthDate { get; set; }
          public string City { get; set; }
          public int Estado { get; set; }

     }

}
