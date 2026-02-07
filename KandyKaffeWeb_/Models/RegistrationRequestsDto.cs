using System.ComponentModel.DataAnnotations;

namespace KandyKaffeWeb_.Models
{
    public class RegistrationRequestsDto
    {
        [Required]
        [EmailAddress]
        public string Email { get; set; }
        
        [Required]
        [Display(Name = "First Name")]
        public string FirstName { get; set; }
        
        [Required]
        [Display(Name = "Last Name")]
        public string LastName { get; set; }
        
        [Required]
        public string PhoneNumber { get; set; }
        
        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; }
        
        [Required]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; }
        
        public string? Role { get; set; }
        
        // Computed property for backward compatibility
        public string Name => $"{FirstName} {LastName}";
    }
}
