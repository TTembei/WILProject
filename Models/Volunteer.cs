using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WMVCS_ST10484249.Models
{
    public class Volunteer
    {
        [Key]
        public Guid VolunteerId { get; set; } = Guid.NewGuid();

        [Required]
        public string UserId { get; set; } = string.Empty;

        [ForeignKey("UserId")]
        public virtual ApplicationUser User { get; set; } = null!;

        [MaxLength(1000)]
        public string? Skills { get; set; }

        [MaxLength(1000)]
        public string? Availability { get; set; }

        [MaxLength(500)]
        public string? EmergencyContact { get; set; }

        [MaxLength(2000)]
        public string? Notes { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public virtual ICollection<Attendance> Attendances { get; set; } = new List<Attendance>();
        public virtual ICollection<Sample> Samples { get; set; } = new List<Sample>();
    }
}
