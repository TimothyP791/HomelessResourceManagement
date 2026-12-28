using System.ComponentModel.DataAnnotations;


namespace HomelessResourceManagement.Models
{
    public class LoginViewModel
    {
        // Properties for the login form
        [Required (ErrorMessage = "Email is required")]
        [EmailAddress(ErrorMessage = "Enter valid Email address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
        public bool RememberMe { get; set; }
    }
}
