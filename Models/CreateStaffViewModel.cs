using System.ComponentModel.DataAnnotations;

namespace HomelessResourceManagement.Models
{
    public class CreateStaffViewModel
    {
        // All fields are required for validation
        [Required]
        [StringLength(50)]
        public string FirstName { get; set; }

        [Required]
        [StringLength(50)]
        public string LastName { get; set; }

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Required]
        [DataType(DataType.Password)]
        [MinLength(8)]
        public string Password { get; set; } = string.Empty;
        // ConfirmPassword property to ensure that the user enters the same password twice
        [Required]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match.")]
        public string ConfirmPassword { get; set; } = string.Empty;
    }
} // Warning Creat Administrator Account first so that you can create staff accounts. 12/28/26
