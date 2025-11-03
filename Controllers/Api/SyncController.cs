using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WMVCS_ST10484249.Models.DTOs;
using WMVCS_ST10484249.Services;

namespace WMVCS_ST10484249.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SyncController : ControllerBase
    {
        private readonly ISyncService _syncService;
        private readonly ILogger<SyncController> _logger;

        public SyncController(ISyncService syncService, ILogger<SyncController> logger)
        {
            _syncService = syncService;
            _logger = logger;
        }

        [HttpPost]
        public async Task<IActionResult> Sync([FromBody] SyncRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (userId == null)
                {
                    return Unauthorized();
                }

                var result = await _syncService.ProcessSyncAsync(request, userId);
                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during sync operation");
                return StatusCode(500, new { message = "An error occurred during sync" });
            }
        }

        [HttpGet("pending-samples")]
        public async Task<IActionResult> GetPendingSamples()
        {
            try
            {
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (userId == null)
                {
                    return Unauthorized();
                }

                var samples = await _syncService.GetPendingSamplesAsync(userId);
                return Ok(samples);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting pending samples");
                return StatusCode(500, new { message = "An error occurred" });
            }
        }

        [HttpPost("mark-synced/{sampleId}")]
        public async Task<IActionResult> MarkSampleAsSynced(Guid sampleId)
        {
            try
            {
                var result = await _syncService.MarkSampleAsSyncedAsync(sampleId);
                return Ok(new { success = result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error marking sample as synced");
                return StatusCode(500, new { message = "An error occurred" });
            }
        }

        [HttpPost("retry-sync/{sampleId}")]
        public async Task<IActionResult> RetryFailedSync(Guid sampleId)
        {
            try
            {
                var result = await _syncService.RetryFailedSyncAsync(sampleId);
                return Ok(new { success = result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrying sync");
                return StatusCode(500, new { message = "An error occurred" });
            }
        }

        [HttpGet("conflicts")]
        public async Task<IActionResult> GetConflicts()
        {
            try
            {
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (userId == null)
                {
                    return Unauthorized();
                }

                var conflicts = await _syncService.GetConflictsAsync(userId);
                return Ok(conflicts);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting conflicts");
                return StatusCode(500, new { message = "An error occurred" });
            }
        }

        [HttpPost("resolve-conflict/{conflictId}")]
        public async Task<IActionResult> ResolveConflict(Guid conflictId, [FromBody] ResolveConflictRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var result = await _syncService.ResolveConflictAsync(conflictId, request.Resolution);
                return Ok(new { success = result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error resolving conflict");
                return StatusCode(500, new { message = "An error occurred" });
            }
        }
    }

    public class ResolveConflictRequest
    {
        public string Resolution { get; set; } = string.Empty;
    }
}
