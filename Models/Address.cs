using System.ComponentModel.DataAnnotations;

namespace _8bits.Models
{
    public class Address                //model of neccessary fields needed for addresses. used for profile to update/add address info.
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Country is required.")]
        public string Country { get; set; } = string.Empty; 

        public string? County { get; set; } 

        [Required(ErrorMessage = "City is required.")]
        public string City { get; set; } = string.Empty; 

        [Required(ErrorMessage = "Street is required.")]
        public string Street { get; set; } = string.Empty; 

        [Required(ErrorMessage = "PostCode is required.")]
        public string PostCode { get; set; } = string.Empty;

        public string UserId { get; set; } = string.Empty;
    }
}
