using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WMVCS_ST10484249.Models
{
    public class Attendance
    {
        [Key]
        public Guid AttendanceId { get; set; } = Guid.NewGuid();

        [Required]
        public Guid EventId { get; set; }

        [ForeignKey("EventId")]
        public virtual Event Event { get; set; } = null!;

        [Required]
        public Guid VolunteerId { get; set; }

        [ForeignKey("VolunteerId")]
        public virtual Volunteer Volunteer { get; set; } = null!;

        public DateTime? CheckInTime { get; set; }

        public DateTime? CheckOutTime { get; set; }

        public double? CheckInLatitude { get; set; }

        public double? CheckInLongitude { get; set; }

        public double? CheckOutLatitude { get; set; }

        public double? CheckOutLongitude { get; set; }

        [MaxLength(1000)]
        public string? Notes { get; set; }

        public AttendanceStatus Status { get; set; } = AttendanceStatus.Registered;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }
    }

    public enum AttendanceStatus
    {
        Registered = 0,
        CheckedIn = 1,
        CheckedOut = 2,
        NoShow = 3,
        Cancelled = 4
    }
}
