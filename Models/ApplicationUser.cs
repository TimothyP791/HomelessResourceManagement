using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations;

// Used for Administrator and CaseWorker accounts.
namespace HomelessResourceManagement.Models
{
    public class ApplicationUser : IdentityUser
    {
        // Identity user properties (Id, UserName, Email, PasswordHash, etc.) are inherited from IdentityUser
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public bool IsActive { get; set; } = true;
    }
}
