using System.ComponentModel.DataAnnotations;

namespace Festivali.Models
{
    public class LoginDTO
    {
        [Required(ErrorMessage = "Username is requries")]
        public string Username { get; set; }
        [Required(ErrorMessage = "Password is requried")]
        public string Password { get; set; }
    }
}
