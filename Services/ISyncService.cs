using WMVCS_ST10484249.Models;
using WMVCS_ST10484249.Models.DTOs;

namespace WMVCS_ST10484249.Services
{
    public interface ISyncService
    {
        Task<SyncResponse> ProcessSyncAsync(SyncRequest request, string userId);
        Task<List<Sample>> GetPendingSamplesAsync(string userId);
        Task<bool> MarkSampleAsSyncedAsync(Guid sampleId);
        Task<bool> RetryFailedSyncAsync(Guid sampleId);
        Task<List<SyncConflict>> GetConflictsAsync(string userId);
        Task<bool> ResolveConflictAsync(Guid conflictId, string resolution);
    }
}
