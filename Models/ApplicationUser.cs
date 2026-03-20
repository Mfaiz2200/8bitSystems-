using Microsoft.AspNetCore.Identity;

namespace _8bits.Models
{
    public class ApplicationUser : IdentityUser      //model of neccessary fields for users. used by usermanager and signinmanager.
    {
        public string FirstName { get; set; } = "";
        public string LastName { get; set; } = "";
        public DateTime CreatedAt { get; set; }

    }
}
