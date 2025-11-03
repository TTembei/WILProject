using Microsoft.EntityFrameworkCore;
using WMVCS_ST10484249.Data;
using WMVCS_ST10484249.Models;
using WMVCS_ST10484249.Models.DTOs;

namespace WMVCS_ST10484249.Services
{
    public class SyncService : ISyncService
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<SyncService> _logger;

        public SyncService(ApplicationDbContext context, ILogger<SyncService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<SyncResponse> ProcessSyncAsync(SyncRequest request, string userId)
        {
            var response = new SyncResponse();
            var conflicts = new List<SyncConflict>();

            try
            {
                foreach (var operation in request.Operations)
                {
                    var result = await ProcessOperationAsync(operation, userId);
                    response.Results.Add(result);

                    if (!result.Success && result.Error?.Contains("conflict") == true)
                    {
                        // Handle conflict
                        var conflict = await CreateConflictAsync(operation, result.Error);
                        if (conflict != null)
                        {
                            conflicts.Add(conflict);
                        }
                    }
                }

                response.Conflicts = conflicts;
                _logger.LogInformation("Sync processed for user {UserId}: {SuccessCount}/{TotalCount} successful", 
                    userId, response.Results.Count(r => r.Success), response.Results.Count);

                return response;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing sync for user {UserId}", userId);
                throw;
            }
        }

        private async Task<SyncResult> ProcessOperationAsync(SyncOperation operation, string userId)
        {
            try
            {
                switch (operation.Entity.ToLower())
                {
                    case "sample":
                        return await ProcessSampleOperationAsync(operation, userId);
                    case "media":
                        return await ProcessMediaOperationAsync(operation, userId);
                    default:
                        return new SyncResult
                        {
                            ClientGeneratedId = operation.ClientGeneratedId,
                            Success = false,
                            Error = $"Unknown entity type: {operation.Entity}"
                        };
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing operation {OperationId}", operation.ClientGeneratedId);
                return new SyncResult
                {
                    ClientGeneratedId = operation.ClientGeneratedId,
                    Success = false,
                    Error = ex.Message
                };
            }
        }

        private async Task<SyncResult> ProcessSampleOperationAsync(SyncOperation operation, string userId)
        {
            try
            {
                var payload = System.Text.Json.JsonSerializer.Deserialize<SampleSyncPayload>(
                    operation.Payload.ToString()!, 
                    new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (payload == null)
                {
                    return new SyncResult
                    {
                        ClientGeneratedId = operation.ClientGeneratedId,
                        Success = false,
                        Error = "Invalid payload format"
                    };
                }

                // Check for existing sample with same client ID
                var existingSample = await _context.Samples
                    .FirstOrDefaultAsync(s => s.ClientGeneratedId == operation.ClientGeneratedId);

                if (existingSample != null)
                {
                    // Update existing sample
                    if (operation.Operation.ToLower() == "update")
                    {
                        await UpdateSampleAsync(existingSample, payload);
                        return new SyncResult
                        {
                            ClientGeneratedId = operation.ClientGeneratedId,
                            ServerId = existingSample.SampleId.ToString(),
                            Success = true,
                            Operation = "update"
                        };
                    }
                    else if (operation.Operation.ToLower() == "delete")
                    {
                        _context.Samples.Remove(existingSample);
                        await _context.SaveChangesAsync();
                        return new SyncResult
                        {
                            ClientGeneratedId = operation.ClientGeneratedId,
                            ServerId = existingSample.SampleId.ToString(),
                            Success = true,
                            Operation = "delete"
                        };
                    }
                }
                else if (operation.Operation.ToLower() == "create")
                {
                    // Create new sample
                    var sample = await CreateSampleAsync(payload, userId, operation.ClientGeneratedId);
                    return new SyncResult
                    {
                        ClientGeneratedId = operation.ClientGeneratedId,
                        ServerId = sample.SampleId.ToString(),
                        Success = true,
                        Operation = "create"
                    };
                }

                return new SyncResult
                {
                    ClientGeneratedId = operation.ClientGeneratedId,
                    Success = false,
                    Error = "Operation not supported or sample not found"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing sample operation {ClientId}", operation.ClientGeneratedId);
                return new SyncResult
                {
                    ClientGeneratedId = operation.ClientGeneratedId,
                    Success = false,
                    Error = ex.Message
                };
            }
        }

        private async Task<SyncResult> ProcessMediaOperationAsync(SyncOperation operation, string userId)
        {
            try
            {
                var payload = System.Text.Json.JsonSerializer.Deserialize<MediaSyncPayload>(
                    operation.Payload.ToString()!,
                    new System.Text.Json.JsonSerializerOptions { PropertyNameCaseInsensitive = true });

                if (payload == null)
                {
                    return new SyncResult
                    {
                        ClientGeneratedId = operation.ClientGeneratedId,
                        Success = false,
                        Error = "Invalid media payload format"
                    };
                }

                // In a real application, you would handle media upload here
                // For now, we'll just return success
                return new SyncResult
                {
                    ClientGeneratedId = operation.ClientGeneratedId,
                    Success = true,
                    Operation = "create"
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing media operation {ClientId}", operation.ClientGeneratedId);
                return new SyncResult
                {
                    ClientGeneratedId = operation.ClientGeneratedId,
                    Success = false,
                    Error = ex.Message
                };
            }
        }

        private async Task<Sample> CreateSampleAsync(SampleSyncPayload payload, string userId, string clientGeneratedId)
        {
            var volunteer = await _context.Volunteers
                .FirstOrDefaultAsync(v => v.UserId == userId);

            if (volunteer == null)
            {
                throw new InvalidOperationException("Volunteer profile not found");
            }

            var sample = new Sample
            {
                ProjectId = Guid.Parse(payload.ProjectId!),
                VolunteerId = volunteer.VolunteerId,
                Timestamp = payload.Timestamp,
                Latitude = payload.Latitude,
                Longitude = payload.Longitude,
                PH = payload.PH,
                Turbidity = payload.Turbidity,
                Temperature = payload.Temperature,
                Conductivity = payload.Conductivity,
                Notes = payload.Notes,
                MediaLocation = payload.MediaLocation,
                ClientGeneratedId = clientGeneratedId,
                SyncStatus = SyncStatus.Synced,
                CreatedAt = DateTime.UtcNow
            };

            _context.Samples.Add(sample);
            await _context.SaveChangesAsync();

            return sample;
        }

        private async Task UpdateSampleAsync(Sample existingSample, SampleSyncPayload payload)
        {
            existingSample.Timestamp = payload.Timestamp;
            existingSample.Latitude = payload.Latitude;
            existingSample.Longitude = payload.Longitude;
            existingSample.PH = payload.PH;
            existingSample.Turbidity = payload.Turbidity;
            existingSample.Temperature = payload.Temperature;
            existingSample.Conductivity = payload.Conductivity;
            existingSample.Notes = payload.Notes;
            existingSample.MediaLocation = payload.MediaLocation;
            existingSample.UpdatedAt = DateTime.UtcNow;
            existingSample.SyncStatus = SyncStatus.Synced;

            await _context.SaveChangesAsync();
        }

        private async Task<SyncConflict?> CreateConflictAsync(SyncOperation operation, string error)
        {
            // In a real application, you would create a conflict record in the database
            // For now, we'll return null
            await Task.CompletedTask;
            return null;
        }

        public async Task<List<Sample>> GetPendingSamplesAsync(string userId)
        {
            try
            {
                var volunteer = await _context.Volunteers
                    .FirstOrDefaultAsync(v => v.UserId == userId);

                if (volunteer == null)
                {
                    return new List<Sample>();
                }

                return await _context.Samples
                    .Where(s => s.VolunteerId == volunteer.VolunteerId && 
                               s.SyncStatus != SyncStatus.Synced)
                    .OrderBy(s => s.CreatedAt)
                    .ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting pending samples for user {UserId}", userId);
                return new List<Sample>();
            }
        }

        public async Task<bool> MarkSampleAsSyncedAsync(Guid sampleId)
        {
            try
            {
                var sample = await _context.Samples.FindAsync(sampleId);
                if (sample == null) return false;

                sample.SyncStatus = SyncStatus.Synced;
                sample.LastSyncAttempt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error marking sample {SampleId} as synced", sampleId);
                return false;
            }
        }

        public async Task<bool> RetryFailedSyncAsync(Guid sampleId)
        {
            try
            {
                var sample = await _context.Samples.FindAsync(sampleId);
                if (sample == null) return false;

                sample.SyncStatus = SyncStatus.Queued;
                sample.SyncAttempts++;
                sample.LastSyncAttempt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                return true;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrying sync for sample {SampleId}", sampleId);
                return false;
            }
        }

        public async Task<List<SyncConflict>> GetConflictsAsync(string userId)
        {
            // In a real application, you would retrieve conflicts from the database
            await Task.CompletedTask;
            return new List<SyncConflict>();
        }

        public async Task<bool> ResolveConflictAsync(Guid conflictId, string resolution)
        {
            // In a real application, you would resolve the conflict in the database
            await Task.CompletedTask;
            return true;
        }
    }
}
