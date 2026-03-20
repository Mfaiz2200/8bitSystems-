using System.ComponentModel.DataAnnotations;

namespace _8bits.Models
{
    public class Profile        //for personal info on profile.
    {
        [Required(ErrorMessage ="First Name is required.")]
        public string FirstName { get; set; } = string.Empty;

        [Required(ErrorMessage ="Last Name is required.")]
        public string LastName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email is required.")]
        [EmailAddress(ErrorMessage = "Invalid Email Address.")]
        public string Email { get; set; } = string.Empty;

        [Phone(ErrorMessage = "Invalid Phone Number format.")]
        public string? PhoneNumber { get; set; }
    }
}
