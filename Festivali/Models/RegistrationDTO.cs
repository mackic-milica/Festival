using Microsoft.Extensions.Diagnostics.HealthChecks;
using System.ComponentModel.DataAnnotations;
namespace Festivali.Models
{
    public class RegistrationDTO
    {
        [Required(ErrorMessage = "User name is require")]
        public string Username { get; set; }
        [Required(ErrorMessage = "Email is required")]
        public string Email { get; set; }

        [Required(ErrorMessage = "Password is requred")]
        public string Password { get; set; }

    }
}
