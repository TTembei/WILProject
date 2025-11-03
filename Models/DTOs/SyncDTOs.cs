using System.ComponentModel.DataAnnotations;

namespace WMVCS_ST10484249.Models.DTOs
{
    public class SyncRequest
    {
        [Required]
        public string ClientId { get; set; } = string.Empty;

        [Required]
        public List<SyncOperation> Operations { get; set; } = new List<SyncOperation>();

        public DateTime? LastSyncedAt { get; set; }
    }

    public class SyncOperation
    {
        [Required]
        public string ClientGeneratedId { get; set; } = string.Empty;

        [Required]
        public string Entity { get; set; } = string.Empty;

        [Required]
        public string Operation { get; set; } = string.Empty; // create, update, delete

        [Required]
        public object Payload { get; set; } = null!;

        public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    }

    public class SyncResponse
    {
        public List<SyncResult> Results { get; set; } = new List<SyncResult>();
        public DateTime ServerTimestamp { get; set; } = DateTime.UtcNow;
        public List<SyncConflict> Conflicts { get; set; } = new List<SyncConflict>();
    }

    public class SyncResult
    {
        public string ClientGeneratedId { get; set; } = string.Empty;
        public string? ServerId { get; set; }
        public bool Success { get; set; }
        public string? Error { get; set; }
        public string Operation { get; set; } = string.Empty;
    }

    public class SyncConflict
    {
        public string ClientGeneratedId { get; set; } = string.Empty;
        public string? ServerId { get; set; }
        public string ConflictType { get; set; } = string.Empty;
        public object ClientData { get; set; } = null!;
        public object ServerData { get; set; } = null!;
        public string Resolution { get; set; } = string.Empty; // client_wins, server_wins, manual
    }

    public class SampleSyncPayload
    {
        public string? ProjectId { get; set; }
        public string? VolunteerId { get; set; }
        public DateTime Timestamp { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public decimal? PH { get; set; }
        public decimal? Turbidity { get; set; }
        public decimal? Temperature { get; set; }
        public decimal? Conductivity { get; set; }
        public string? Notes { get; set; }
        public string? MediaLocation { get; set; }
    }

    public class MediaSyncPayload
    {
        public string? SampleClientId { get; set; }
        public string? SampleServerId { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FileUrl { get; set; } = string.Empty;
        public string ContentType { get; set; } = string.Empty;
        public long FileSize { get; set; }
    }
}
