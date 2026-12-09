using System.ComponentModel.DataAnnotations;

namespace HomelessResourceManagement.Models
{
    public class Client
    {
        public int ClientId { get; set; }
        [Required]
        [StringLength(50)]
        public string FirstName { get; set; }
        [Required]
        [StringLength(50)]
        public string LastName { get; set; }
        [Phone]
        public string? PhoneNumber { get; set; }
        [EmailAddress]
        public string? Email { get; set; }

        public DateTime DateCreated { get; set; } = DateTime.UtcNow;

        public bool IsActive { get; set; } = true;

        // Navigation property for related CaseRecords
        public ICollection<CaseRecord> CaseRecords { get; set; } = new List<CaseRecord>();
    }
}
