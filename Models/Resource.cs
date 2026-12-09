
using System.ComponentModel.DataAnnotations;

namespace HomelessResourceManagement.Models
{
    public class Resource
    {
        public int ResourceId { get; set; }

        [Required]
        [StringLength(150)]
        public string ResourceName { get; set; } = string.Empty;

        [Required]
        [StringLength(50)]
        public string ResourceType { get; set; } = string.Empty;

        [StringLength(200)]
        public string? Address { get; set; }

        [Phone]
        public string? PhoneNumber { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;

        public ICollection<ResourceReferral> ResourceReferrals { get; set; }
            = new List<ResourceReferral>();
    }
}

