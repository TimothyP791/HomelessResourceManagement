using System.ComponentModel.DataAnnotations;

namespace HomelessResourceManagement.Models
{
    public class CaseRecord
    {
        public int CaseRecordId { get; set; }
        [Required]
        public int ClientId { get; set; }
        // Navigation property for the related Client
        public Client Client { get; set; } = null!;
        
        //AssignedCaseWorker relationship
        public string? AssignedCaseWorkerId { get; set; }

        public ApplicationUser? AssignedCaseworker { get; set; }

        [Required]
        [StringLength(100)]
        public string CaseTitle { get; set; } = String.Empty;

        [StringLength(1000)]
        public string? Description { get; set; }

        [StringLength(30)]
        public string Status { get; set; } = "Open";
        [StringLength(30)]
        public string Priority { get; set; } = "Normal";

        public DateTime DateOpened { get; set; } = DateTime.UtcNow;

        public DateTime? DateClosed { get; set; }

        // Related Records
        public ICollection<CaseNote> CaseNotes { get; set; } = new List<CaseNote>();

        public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();

        public ICollection<ResourceReferral> ResourceReferals { get; set; } = new List<ResourceReferral>();
    }
}
