using Microsoft.AspNetCore.Identity; //sve ono što korisniku treba: korisničko ime, email, šifra (hash), zaključavanje naloga, broj pogrešnih pokušaja itd

namespace Festivali.Models
{
    public class ApplicationUser : IdentityUser
    {
    }
}

