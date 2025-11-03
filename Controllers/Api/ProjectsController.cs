using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WMVCS_ST10484249.Data;
using WMVCS_ST10484249.Models;
using System.ComponentModel.DataAnnotations;

namespace WMVCS_ST10484249.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProjectsController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<ProjectsController> _logger;

        public ProjectsController(ApplicationDbContext context, ILogger<ProjectsController> logger)
        {
            _context = context;
            _logger = logger;
        }

        [HttpGet]
        public async Task<IActionResult> GetProjects(
            [FromQuery] ProjectStatus? status = null,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            try
            {
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                // Try to get role from multiple possible claim types
                var userRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value 
                    ?? User.FindFirst("role")?.Value;

                _logger.LogInformation("GetProjects called - UserId: {UserId}, Role: {Role}, StatusFilter: {Status}", 
                    userId, userRole, status);

                var query = _context.Projects
                    .Include(p => p.CreatedByUser)
                    .AsQueryable();

                // Apply role-based filtering
                if (userRole != "Admin" && userRole != "ProjectManager")
                {
                    // Volunteers and Field Officers can only see active projects they're involved in
                    var volunteer = await _context.Volunteers
                        .FirstOrDefaultAsync(v => v.UserId == userId);
                    
                    if (volunteer != null)
                    {
                        query = query.Where(p => p.Status == ProjectStatus.Active);
                        _logger.LogInformation("Applied active projects filter for volunteer {VolunteerId}", volunteer.VolunteerId);
                    }
                    else
                    {
                        _logger.LogWarning("User {UserId} with role {Role} has no volunteer record", userId, userRole);
                        return Forbid();
                    }
                }

                // Apply status filter
                if (status.HasValue)
                {
                    query = query.Where(p => p.Status == status.Value);
                    _logger.LogInformation("Applied status filter: {Status}", status);
                }

                var totalCount = await query.CountAsync();
                var projects = await query
                    .OrderByDescending(p => p.CreatedAt)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(p => new ProjectDto
                    {
                        ProjectId = p.ProjectId,
                        Title = p.Title,
                        Description = p.Description,
                        Objectives = p.Objectives,
                        StartDate = p.StartDate,
                        EndDate = p.EndDate,
                        Status = p.Status,
                        Location = p.Location,
                        CreatedBy = p.CreatedBy,
                        CreatedByName = $"{p.CreatedByUser.FirstName} {p.CreatedByUser.LastName}",
                        CreatedAt = p.CreatedAt,
                        UpdatedAt = p.UpdatedAt,
                        EventCount = p.Events.Count,
                        SampleCount = p.Samples.Count
                    })
                    .ToListAsync();

                _logger.LogInformation("Returning {Count} projects out of {Total} total", projects.Count, totalCount);

                return Ok(new
                {
                    projects,
                    totalCount,
                    page,
                    pageSize,
                    totalPages = (int)Math.Ceiling((double)totalCount / pageSize)
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting projects");
                return StatusCode(500, new { message = "An error occurred" });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetProject(Guid id)
        {
            try
            {
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                // Try to get role from multiple possible claim types
                var userRole = User.FindFirst(System.Security.Claims.ClaimTypes.Role)?.Value 
                    ?? User.FindFirst("role")?.Value;

                var query = _context.Projects
                    .Include(p => p.CreatedByUser)
                    .Include(p => p.Events)
                    .Include(p => p.Samples)
                    .AsQueryable();

                // Apply role-based filtering
                if (userRole != "Admin" && userRole != "ProjectManager")
                {
                    var volunteer = await _context.Volunteers
                        .FirstOrDefaultAsync(v => v.UserId == userId);
                    
                    if (volunteer != null)
                    {
                        query = query.Where(p => p.Status == ProjectStatus.Active);
                    }
                    else
                    {
                        return Forbid();
                    }
                }

                var project = await query
                    .Where(p => p.ProjectId == id)
                    .Select(p => new ProjectDetailDto
                    {
                        ProjectId = p.ProjectId,
                        Title = p.Title,
                        Description = p.Description,
                        Objectives = p.Objectives,
                        StartDate = p.StartDate,
                        EndDate = p.EndDate,
                        Status = p.Status,
                        Location = p.Location,
                        CreatedBy = p.CreatedBy,
                        CreatedByName = $"{p.CreatedByUser.FirstName} {p.CreatedByUser.LastName}",
                        CreatedAt = p.CreatedAt,
                        UpdatedAt = p.UpdatedAt,
                        Events = p.Events.Select(e => new EventSummaryDto
                        {
                            EventId = e.EventId,
                            Title = e.Title,
                            EventDate = e.EventDate,
                            Status = e.Status,
                            MeetPoint = e.MeetPoint
                        }).ToList(),
                        RecentSamples = p.Samples
                            .OrderByDescending(s => s.Timestamp)
                            .Take(10)
                            .Select(s => new SampleSummaryDto
                            {
                                SampleId = s.SampleId,
                                Timestamp = s.Timestamp,
                                PH = s.PH,
                                Temperature = s.Temperature,
                                Turbidity = s.Turbidity
                            }).ToList()
                    })
                    .FirstOrDefaultAsync();

                if (project == null)
                {
                    return NotFound();
                }

                return Ok(project);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting project {ProjectId}", id);
                return StatusCode(500, new { message = "An error occurred" });
            }
        }

        [HttpPost]
        [Authorize(Roles = "Admin,ProjectManager")]
        public async Task<IActionResult> CreateProject([FromBody] CreateProjectRequest request)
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

                var project = new Project
                {
                    Title = request.Title,
                    Description = request.Description,
                    Objectives = request.Objectives,
                    StartDate = request.StartDate,
                    EndDate = request.EndDate,
                    Status = request.Status,
                    Location = request.Location,
                    CreatedBy = userId,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Projects.Add(project);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Project created: {ProjectId} by user {UserId}", project.ProjectId, userId);

                return CreatedAtAction(nameof(GetProject), new { id = project.ProjectId }, new { projectId = project.ProjectId });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating project");
                return StatusCode(500, new { message = "An error occurred" });
            }
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,ProjectManager")]
        public async Task<IActionResult> UpdateProject(Guid id, [FromBody] UpdateProjectRequest request)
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

                var project = await _context.Projects.FindAsync(id);
                if (project == null)
                {
                    return NotFound();
                }

                // Check if user can update this project
                var userRole = User.FindFirst("role")?.Value;
                if (userRole != "Admin" && project.CreatedBy != userId)
                {
                    return Forbid();
                }

                project.Title = request.Title;
                project.Description = request.Description;
                project.Objectives = request.Objectives;
                project.StartDate = request.StartDate;
                project.EndDate = request.EndDate;
                project.Status = request.Status;
                project.Location = request.Location;
                project.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Project updated: {ProjectId} by user {UserId}", id, userId);

                return Ok(new { success = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating project {ProjectId}", id);
                return StatusCode(500, new { message = "An error occurred" });
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> DeleteProject(Guid id)
        {
            try
            {
                var project = await _context.Projects.FindAsync(id);
                if (project == null)
                {
                    return NotFound();
                }

                _context.Projects.Remove(project);
                await _context.SaveChangesAsync();

                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                _logger.LogInformation("Project deleted: {ProjectId} by user {UserId}", id, userId);

                return Ok(new { success = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting project {ProjectId}", id);
                return StatusCode(500, new { message = "An error occurred" });
            }
        }
    }

    public class ProjectDto
    {
        public Guid ProjectId { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string? Objectives { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public ProjectStatus Status { get; set; }
        public string? Location { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public string CreatedByName { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public int EventCount { get; set; }
        public int SampleCount { get; set; }
    }

    public class ProjectDetailDto : ProjectDto
    {
        public List<EventSummaryDto> Events { get; set; } = new List<EventSummaryDto>();
        public List<SampleSummaryDto> RecentSamples { get; set; } = new List<SampleSummaryDto>();
    }

    public class EventSummaryDto
    {
        public Guid EventId { get; set; }
        public string Title { get; set; } = string.Empty;
        public DateTime EventDate { get; set; }
        public EventStatus Status { get; set; }
        public string? MeetPoint { get; set; }
    }

    public class SampleSummaryDto
    {
        public Guid SampleId { get; set; }
        public DateTime Timestamp { get; set; }
        public decimal? PH { get; set; }
        public decimal? Temperature { get; set; }
        public decimal? Turbidity { get; set; }
    }

    public class CreateProjectRequest
    {
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string? Description { get; set; }

        [MaxLength(2000)]
        public string? Objectives { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public ProjectStatus Status { get; set; } = ProjectStatus.Planning;

        [MaxLength(500)]
        public string? Location { get; set; }
    }

    public class UpdateProjectRequest
    {
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string? Description { get; set; }

        [MaxLength(2000)]
        public string? Objectives { get; set; }

        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public ProjectStatus Status { get; set; }

        [MaxLength(500)]
        public string? Location { get; set; }
    }
}
