using System.ComponentModel.DataAnnotations;

namespace Authentication.DTOs
{
    public class RegisterRequestDTO
    {

        [Required]
        public string Name { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        //[Required]
        //[RegularExpression(@"^[6-9]\d{9}$",
        //ErrorMessage = "Phone number must be a valid 10-digit Indian mobile number.")]
        //public string PhoneNumber { get; set; } = string.Empty;

        [Required]
        [MinLength(6)]
        public string Password { get; set; } = string.Empty;
    }
}
