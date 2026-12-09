
using System.ComponentModel.DataAnnotations;

namespace HomelessResourceManagement.Models
{
    public class Appointment
    {
        public int AppointmentId { get; set; }

        [Required]
        public int CaseRecordId { get; set; }

        public CaseRecord CaseRecord { get; set; } = null!;

        [Required]
        public DateTime AppointmentDate { get; set; }

        [StringLength(200)]
        public string? Location { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }

        [StringLength(30)]
        public string Status { get; set; } = "Scheduled";
    }
}

