using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WMVCS_ST10484249.Data;
using WMVCS_ST10484249.Models;
using WMVCS_ST10484249.Models.DTOs;
using System.ComponentModel.DataAnnotations;

namespace WMVCS_ST10484249.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class SamplesController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<SamplesController> _logger;

        public SamplesController(ApplicationDbContext context, ILogger<SamplesController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetSamples(
            [FromQuery] Guid? projectId = null,
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 50)
        {
            try
            {
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (userId == null)
                {
                    return Unauthorized();
                }

                var userRole = User.FindFirst("role")?.Value;
                var query = _context.Samples
                    .Include(s => s.Project)
                    .Include(s => s.Volunteer)
                    .ThenInclude(v => v.User)
                    .AsQueryable();

                // Apply role-based filtering
                if (userRole != "Admin" && userRole != "ProjectManager")
                {
                    var volunteer = await _context.Volunteers
                        .FirstOrDefaultAsync(v => v.UserId == userId);
                    
                    if (volunteer != null)
                    {
                        query = query.Where(s => s.VolunteerId == volunteer.VolunteerId);
                    }
                    else
                    {
                        return Forbid();
                    }
                }

                // Apply filters
                if (projectId.HasValue)
                {
                    query = query.Where(s => s.ProjectId == projectId.Value);
                }

                if (startDate.HasValue)
                {
                    query = query.Where(s => s.Timestamp >= startDate.Value);
                }

                if (endDate.HasValue)
                {
                    query = query.Where(s => s.Timestamp <= endDate.Value);
                }

                // Apply pagination
                var totalCount = await query.CountAsync();
                var samples = await query
                    .OrderByDescending(s => s.Timestamp)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(s => new SampleDto
                    {
                        SampleId = s.SampleId,
                        ProjectId = s.ProjectId,
                        ProjectTitle = s.Project.Title,
                        VolunteerId = s.VolunteerId,
                        VolunteerName = $"{s.Volunteer.User.FirstName} {s.Volunteer.User.LastName}",
                        Timestamp = s.Timestamp,
                        Latitude = s.Latitude,
                        Longitude = s.Longitude,
                        PH = s.PH,
                        Turbidity = s.Turbidity,
                        Temperature = s.Temperature,
                        Conductivity = s.Conductivity,
                        Notes = s.Notes,
                        MediaLocation = s.MediaLocation,
                        SyncStatus = s.SyncStatus,
                        CreatedAt = s.CreatedAt
                    })
                    .ToListAsync();

                return Ok(new
                {
                    samples,
                    totalCount,
                    page,
                    pageSize,
                    totalPages = (int)Math.Ceiling((double)totalCount / pageSize)
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting samples");
                return StatusCode(500, new { message = "An error occurred" });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetSample(Guid id)
        {
            try
            {
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (userId == null)
                {
                    return Unauthorized();
                }

                var userRole = User.FindFirst("role")?.Value;
                var query = _context.Samples
                    .Include(s => s.Project)
                    .Include(s => s.Volunteer)
                    .ThenInclude(v => v.User)
                    .AsQueryable();

                // Apply role-based filtering
                if (userRole != "Admin" && userRole != "ProjectManager")
                {
                    var volunteer = await _context.Volunteers
                        .FirstOrDefaultAsync(v => v.UserId == userId);
                    
                    if (volunteer != null)
                    {
                        query = query.Where(s => s.VolunteerId == volunteer.VolunteerId);
                    }
                    else
                    {
                        return Forbid();
                    }
                }

                var sample = await query
                    .Where(s => s.SampleId == id)
                    .Select(s => new SampleDto
                    {
                        SampleId = s.SampleId,
                        ProjectId = s.ProjectId,
                        ProjectTitle = s.Project.Title,
                        VolunteerId = s.VolunteerId,
                        VolunteerName = $"{s.Volunteer.User.FirstName} {s.Volunteer.User.LastName}",
                        Timestamp = s.Timestamp,
                        Latitude = s.Latitude,
                        Longitude = s.Longitude,
                        PH = s.PH,
                        Turbidity = s.Turbidity,
                        Temperature = s.Temperature,
                        Conductivity = s.Conductivity,
                        Notes = s.Notes,
                        MediaLocation = s.MediaLocation,
                        SyncStatus = s.SyncStatus,
                        CreatedAt = s.CreatedAt,
                        UpdatedAt = s.UpdatedAt
                    })
                    .FirstOrDefaultAsync();

                if (sample == null)
                {
                    return NotFound();
                }

                return Ok(sample);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting sample {SampleId}", id);
                return StatusCode(500, new { message = "An error occurred" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CreateSample([FromBody] CreateSampleRequest request)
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

                var volunteer = await _context.Volunteers
                    .FirstOrDefaultAsync(v => v.UserId == userId);

                if (volunteer == null)
                {
                    return BadRequest(new { message = "Volunteer profile not found" });
                }

                var sample = new Sample
                {
                    ProjectId = request.ProjectId,
                    VolunteerId = volunteer.VolunteerId,
                    Timestamp = request.Timestamp,
                    Latitude = request.Latitude,
                    Longitude = request.Longitude,
                    PH = request.PH,
                    Turbidity = request.Turbidity,
                    Temperature = request.Temperature,
                    Conductivity = request.Conductivity,
                    Notes = request.Notes,
                    MediaLocation = request.MediaLocation,
                    ClientGeneratedId = request.ClientGeneratedId,
                    SyncStatus = SyncStatus.Synced,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Samples.Add(sample);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Sample created: {SampleId} by user {UserId}", sample.SampleId, userId);

                return CreatedAtAction(nameof(GetSample), new { id = sample.SampleId }, new { sampleId = sample.SampleId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating sample");
                return StatusCode(500, new { message = "An error occurred" });
            }
        }

        [HttpPost("batch")]
        public async Task<IActionResult> CreateSamplesBatch([FromBody] List<CreateSampleRequest> requests)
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

                var volunteer = await _context.Volunteers
                    .FirstOrDefaultAsync(v => v.UserId == userId);

                if (volunteer == null)
                {
                    return BadRequest(new { message = "Volunteer profile not found" });
                }

                var samples = new List<Sample>();
                foreach (var request in requests)
                {
                    var sample = new Sample
                    {
                        ProjectId = request.ProjectId,
                        VolunteerId = volunteer.VolunteerId,
                        Timestamp = request.Timestamp,
                        Latitude = request.Latitude,
                        Longitude = request.Longitude,
                        PH = request.PH,
                        Turbidity = request.Turbidity,
                        Temperature = request.Temperature,
                        Conductivity = request.Conductivity,
                        Notes = request.Notes,
                        MediaLocation = request.MediaLocation,
                        ClientGeneratedId = request.ClientGeneratedId,
                        SyncStatus = SyncStatus.Synced,
                        CreatedAt = DateTime.UtcNow
                    };

                    samples.Add(sample);
                }

                _context.Samples.AddRange(samples);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Batch of {Count} samples created by user {UserId}", samples.Count, userId);

                return Ok(new { 
                    success = true, 
                    count = samples.Count,
                    sampleIds = samples.Select(s => s.SampleId).ToList()
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating samples batch");
                return StatusCode(500, new { message = "An error occurred" });
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSample(Guid id, [FromBody] UpdateSampleRequest request)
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

                var userRole = User.FindFirst("role")?.Value;
                var sample = await _context.Samples.FindAsync(id);

                if (sample == null)
                {
                    return NotFound();
                }

                // Check permissions
                if (userRole != "Admin" && userRole != "ProjectManager")
                {
                    var volunteer = await _context.Volunteers
                        .FirstOrDefaultAsync(v => v.UserId == userId);
                    
                    if (volunteer == null || sample.VolunteerId != volunteer.VolunteerId)
                    {
                        return Forbid();
                    }
                }

                // Update sample
                sample.Timestamp = request.Timestamp;
                sample.Latitude = request.Latitude;
                sample.Longitude = request.Longitude;
                sample.PH = request.PH;
                sample.Turbidity = request.Turbidity;
                sample.Temperature = request.Temperature;
                sample.Conductivity = request.Conductivity;
                sample.Notes = request.Notes;
                sample.MediaLocation = request.MediaLocation;
                sample.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Sample updated: {SampleId} by user {UserId}", id, userId);

                return Ok(new { success = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating sample {SampleId}", id);
                return StatusCode(500, new { message = "An error occurred" });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteSample(Guid id)
        {
            try
            {
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (userId == null)
                {
                    return Unauthorized();
                }

                var userRole = User.FindFirst("role")?.Value;
                var sample = await _context.Samples.FindAsync(id);

                if (sample == null)
                {
                    return NotFound();
                }

                // Check permissions - only admins can delete samples
                if (userRole != "Admin")
                {
                    return Forbid();
                }

                _context.Samples.Remove(sample);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Sample deleted: {SampleId} by user {UserId}", id, userId);

                return Ok(new { success = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting sample {SampleId}", id);
                return StatusCode(500, new { message = "An error occurred" });
            }
        }
    }

    public class SampleDto
    {
        public Guid SampleId { get; set; }
        public Guid ProjectId { get; set; }
        public string ProjectTitle { get; set; } = string.Empty;
        public Guid VolunteerId { get; set; }
        public string VolunteerName { get; set; } = string.Empty;
        public DateTime Timestamp { get; set; }
        public double? Latitude { get; set; }
        public double? Longitude { get; set; }
        public decimal? PH { get; set; }
        public decimal? Turbidity { get; set; }
        public decimal? Temperature { get; set; }
        public decimal? Conductivity { get; set; }
        public string? Notes { get; set; }
        public string? MediaLocation { get; set; }
        public SyncStatus SyncStatus { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class CreateSampleRequest
    {
        [Required]
        public Guid ProjectId { get; set; }

        [Required]
        public DateTime Timestamp { get; set; }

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

        public string? ClientGeneratedId { get; set; }
    }

    public class UpdateSampleRequest
    {
        [Required]
        public DateTime Timestamp { get; set; }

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
    }
}
