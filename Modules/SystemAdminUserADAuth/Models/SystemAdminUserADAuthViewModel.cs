using System.ComponentModel.DataAnnotations;

namespace WebApplicationPlanta.Models
{
    public class SystemAdminUserADAuthViewModel
    {
        [Required(ErrorMessage = "Usuario requerido")]
        public string Username { get; set; }

        [Required(ErrorMessage = "Contraseña requerida")]
        public string Password { get; set; }
        
    }
}
