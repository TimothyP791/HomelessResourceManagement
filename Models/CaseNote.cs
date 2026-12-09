
using System.ComponentModel.DataAnnotations;

namespace HomelessResourceManagement.Models
{
    public class CaseNote
    {
        public int CaseNoteId { get; set; }

        [Required]
        public int CaseRecordId { get; set; }

        public CaseRecord CaseRecord { get; set; } = null!;

        [Required]
        [StringLength(2000)]
        public string NoteContent { get; set; } = string.Empty;

        public DateTime DateCreated { get; set; } = DateTime.UtcNow;

        public string? CreatedByUserId { get; set; }

        public ApplicationUser? CreatedByUser { get; set; }
    }
}

