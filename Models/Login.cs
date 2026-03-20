using System.ComponentModel.DataAnnotations;

namespace _8bits.Models
{
    public class Login              //used for logging in. 
    {
        [Required]
        public string Email { get; set; } = "";
        [Required]
        public string Password { get; set; } = "";
        public bool RememberMe { get; set; }
    }
}
