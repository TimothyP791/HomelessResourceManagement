
using System.ComponentModel.DataAnnotations;

namespace HomelessResourceManagement.Models
{
    public class ResourceReferral
    {
        public int ResourceReferralId { get; set; }

        [Required]
        public int CaseRecordId { get; set; }

        public CaseRecord CaseRecord { get; set; } = null!;

        [Required]
        public int ResourceId { get; set; }

        public Resource Resource { get; set; } = null!;

        public DateTime ReferralDate { get; set; } = DateTime.UtcNow;

        [StringLength(30)]
        public string Status { get; set; } = "Pending";
    }
}
