using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WMVCS_ST10484249.Models
{
    public class Sample
    {
        [Key]
        public Guid SampleId { get; set; } = Guid.NewGuid();

        [Required]
        public Guid ProjectId { get; set; }

        [ForeignKey("ProjectId")]
        public virtual Project Project { get; set; } = null!;

        [Required]
        public Guid VolunteerId { get; set; }

        [ForeignKey("VolunteerId")]
        public virtual Volunteer Volunteer { get; set; } = null!;

        [Required]
        public DateTime Timestamp { get; set; } = DateTime.UtcNow;

        public double? Latitude { get; set; }

        public double? Longitude { get; set; }

        [Range(0, 14)]
        public decimal? PH { get; set; }

        [Range(0, 1000)]
        public decimal? Turbidity { get; set; }

        [Range(-10, 50)]
        public decimal? Temperature { get; set; }

        [Range(0, 10000)]
        public decimal? Conductivity { get; set; }

        [MaxLength(2000)]
        public string? Notes { get; set; }

        [MaxLength(1000)]
        public string? MediaLocation { get; set; }

        public SyncStatus SyncStatus { get; set; } = SyncStatus.Synced;

        public string? ClientGeneratedId { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public DateTime? UpdatedAt { get; set; }

        public DateTime? LastSyncAttempt { get; set; }

        public int SyncAttempts { get; set; } = 0;

        [MaxLength(1000)]
        public string? LastSyncError { get; set; }
    }

    public enum SyncStatus
    {
        Synced = 0,
        Queued = 1,
        Syncing = 2,
        Failed = 3,
        Conflict = 4
    }
}
