using System.ComponentModel.DataAnnotations;

namespace _8bits.Models
{
    public class ChangePassword         //used in profile to change password.
    {
        [Required(ErrorMessage = "Current Password is required.")]
        [DataType(DataType.Password)]
        public string PasswordOld { get; set; } = string.Empty;

        [Required(ErrorMessage = "New Password is required.")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Confirm Password and New Password do not match.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
