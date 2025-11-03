using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using WMVCS_ST10484249.Data;
using WMVCS_ST10484249.Models;

namespace WMVCS_ST10484249.Controllers
{
    [Authorize(Roles = "Admin,ProjectManager")]
    public class AdminController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<AdminController> _logger;

        public AdminController(ApplicationDbContext context, ILogger<AdminController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IActionResult Dashboard()
        {
            return View();
        }

        [HttpGet]
        [Route("api/admin/statistics")]
        public async Task<IActionResult> GetStatistics()
        {
            try
            {
                var statistics = new
                {
                    totalProjects = await _context.Projects.CountAsync(),
                    activeVolunteers = await _context.Volunteers.CountAsync(),
                    totalSamples = await _context.Samples.CountAsync(),
                    pendingSync = await _context.Samples.CountAsync(s => s.SyncStatus != SyncStatus.Synced),
                    activeProjects = await _context.Projects.CountAsync(p => p.Status == ProjectStatus.Active),
                    completedProjects = await _context.Projects.CountAsync(p => p.Status == ProjectStatus.Completed),
                    totalEvents = await _context.Events.CountAsync(),
                    upcomingEvents = await _context.Events.CountAsync(e => e.EventDate > DateTime.UtcNow)
                };

                return Ok(statistics);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting admin statistics");
                return StatusCode(500, new { message = "An error occurred" });
            }
        }

        [HttpGet]
        [Route("api/admin/reports/summary")]
        public async Task<IActionResult> GetSummaryReport(
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null,
            [FromQuery] Guid? projectId = null)
        {
            try
            {
                var start = startDate ?? DateTime.UtcNow.AddMonths(-1);
                var end = endDate ?? DateTime.UtcNow;

                var query = _context.Samples
                    .Include(s => s.Project)
                    .Include(s => s.Volunteer)
                    .ThenInclude(v => v.User)
                    .Where(s => s.Timestamp >= start && s.Timestamp <= end);

                if (projectId.HasValue)
                {
                    query = query.Where(s => s.ProjectId == projectId.Value);
                }

                var samples = await query.ToListAsync();

                var report = new
                {
                    period = new { start, end },
                    totalSamples = samples.Count,
                    uniqueVolunteers = samples.Select(s => s.VolunteerId).Distinct().Count(),
                    projects = samples.Select(s => s.ProjectId).Distinct().Count(),
                    averagePH = samples.Where(s => s.PH.HasValue).Average(s => s.PH.Value),
                    averageTemperature = samples.Where(s => s.Temperature.HasValue).Average(s => s.Temperature.Value),
                    averageTurbidity = samples.Where(s => s.Turbidity.HasValue).Average(s => s.Turbidity.Value),
                    averageConductivity = samples.Where(s => s.Conductivity.HasValue).Average(s => s.Conductivity.Value),
                    samplesByProject = samples.GroupBy(s => s.Project.Title)
                        .Select(g => new { project = g.Key, count = g.Count() })
                        .OrderByDescending(x => x.count)
                        .Take(10),
                    samplesByVolunteer = samples.GroupBy(s => $"{s.Volunteer.User.FirstName} {s.Volunteer.User.LastName}")
                        .Select(g => new { volunteer = g.Key, count = g.Count() })
                        .OrderByDescending(x => x.count)
                        .Take(10)
                };

                return Ok(report);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating summary report");
                return StatusCode(500, new { message = "An error occurred" });
            }
        }

        [HttpGet]
        [Route("api/admin/export/csv")]
        public async Task<IActionResult> ExportCsv(
            [FromQuery] DateTime? startDate = null,
            [FromQuery] DateTime? endDate = null,
            [FromQuery] Guid? projectId = null)
        {
            try
            {
                var start = startDate ?? DateTime.UtcNow.AddMonths(-1);
                var end = endDate ?? DateTime.UtcNow;

                var query = _context.Samples
                    .Include(s => s.Project)
                    .Include(s => s.Volunteer)
                    .ThenInclude(v => v.User)
                    .Where(s => s.Timestamp >= start && s.Timestamp <= end);

                if (projectId.HasValue)
                {
                    query = query.Where(s => s.ProjectId == projectId.Value);
                }

                var samples = await query
                    .OrderBy(s => s.Timestamp)
                    .ToListAsync();

                var csv = new System.Text.StringBuilder();
                csv.AppendLine("SampleId,Project,Volunteer,Timestamp,Latitude,Longitude,pH,Temperature,Turbidity,Conductivity,Notes,SyncStatus");

                foreach (var sample in samples)
                {
                    csv.AppendLine($"{sample.SampleId},{sample.Project.Title},{sample.Volunteer.User.FirstName} {sample.Volunteer.User.LastName},{sample.Timestamp:yyyy-MM-dd HH:mm:ss},{sample.Latitude},{sample.Longitude},{sample.PH},{sample.Temperature},{sample.Turbidity},{sample.Conductivity},\"{sample.Notes}\",{sample.SyncStatus}");
                }

                var bytes = System.Text.Encoding.UTF8.GetBytes(csv.ToString());
                var fileName = $"WMVCS_Samples_{start:yyyyMMdd}_{end:yyyyMMdd}.csv";

                return File(bytes, "text/csv", fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error exporting CSV");
                return StatusCode(500, new { message = "An error occurred" });
            }
        }

        [HttpGet]
        [Route("api/admin/users")]
        public async Task<IActionResult> GetUsers(
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20,
            [FromQuery] string? role = null,
            [FromQuery] bool? isActive = null)
        {
            try
            {
                var query = _context.Users.AsQueryable();

                if (!string.IsNullOrEmpty(role))
                {
                    var roleEnum = Enum.Parse<UserRole>(role);
                    query = query.Where(u => u.Role == roleEnum);
                }

                if (isActive.HasValue)
                {
                    query = query.Where(u => u.IsActive == isActive.Value);
                }

                var totalCount = await query.CountAsync();
                var users = await query
                    .OrderBy(u => u.LastName)
                    .ThenBy(u => u.FirstName)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(u => new
                    {
                        u.Id,
                        u.FirstName,
                        u.LastName,
                        u.Email,
                        u.Phone,
                        u.Role,
                        u.IsActive,
                        u.CreatedAt,
                        u.LastLoginAt,
                        volunteerCount = u.Volunteers.Count,
                        sampleCount = u.Samples.Count
                    })
                    .ToListAsync();

                return Ok(new
                {
                    users,
                    totalCount,
                    page,
                    pageSize,
                    totalPages = (int)Math.Ceiling((double)totalCount / pageSize)
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting users");
                return StatusCode(500, new { message = "An error occurred" });
            }
        }

        [HttpPost]
        [Route("api/admin/users/{userId}/toggle-status")]
        public async Task<IActionResult> ToggleUserStatus(string userId)
        {
            try
            {
                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                {
                    return NotFound();
                }

                user.IsActive = !user.IsActive;
                await _context.SaveChangesAsync();

                _logger.LogInformation("User status toggled: {UserId} to {Status}", userId, user.IsActive);

                return Ok(new { success = true, isActive = user.IsActive });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error toggling user status for {UserId}", userId);
                return StatusCode(500, new { message = "An error occurred" });
            }
        }

        // Settings Management API
        [HttpGet]
        [Route("api/admin/settings")]
        public async Task<IActionResult> GetSettings([FromQuery] string? category = null)
        {
            try
            {
                var query = _context.SystemSettings.AsQueryable();
                if (!string.IsNullOrEmpty(category))
                {
                    query = query.Where(s => s.Category == category);
                }

                var settings = await query
                    .OrderBy(s => s.Category)
                    .ThenBy(s => s.Key)
                    .Select(s => new
                    {
                        s.Key,
                        s.Value,
                        s.Category,
                        s.Description,
                        s.UpdatedAt
                    })
                    .ToListAsync();

                return Ok(settings);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting settings");
                return StatusCode(500, new { message = "An error occurred" });
            }
        }

        [HttpGet]
        [Route("api/admin/settings/{key}")]
        public async Task<IActionResult> GetSetting(string key)
        {
            try
            {
                var setting = await _context.SystemSettings.FindAsync(key);
                if (setting == null)
                {
                    return NotFound(new { message = "Setting not found" });
                }

                return Ok(new
                {
                    setting.Key,
                    setting.Value,
                    setting.Category,
                    setting.Description
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting setting {Key}", key);
                return StatusCode(500, new { message = "An error occurred" });
            }
        }

        [HttpPost]
        [Route("api/admin/settings")]
        public async Task<IActionResult> SaveSettings([FromBody] Dictionary<string, object> settings)
        {
            try
            {
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized();
                }

                foreach (var kvp in settings)
                {
                    var existing = await _context.SystemSettings.FindAsync(kvp.Key);
                    var value = kvp.Value?.ToString() ?? string.Empty;

                    if (existing != null)
                    {
                        existing.PreviousValue = existing.Value;
                        existing.Value = value;
                        existing.UpdatedBy = userId;
                        existing.UpdatedAt = DateTime.UtcNow;
                    }
                    else
                    {
                        var newSetting = new SystemSetting
                        {
                            Key = kvp.Key,
                            Value = value,
                            Category = DetermineCategory(kvp.Key),
                            UpdatedBy = userId,
                            UpdatedAt = DateTime.UtcNow
                        };
                        _context.SystemSettings.Add(newSetting);
                    }
                }

                await _context.SaveChangesAsync();
                _logger.LogInformation("Settings saved by user {UserId}", userId);

                return Ok(new { success = true, message = "Settings saved successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error saving settings");
                return StatusCode(500, new { message = "An error occurred saving settings" });
            }
        }

        [HttpPost]
        [Route("api/admin/settings/test-connection")]
        public async Task<IActionResult> TestDatabaseConnection()
        {
            try
            {
                var canConnect = await _context.Database.CanConnectAsync();
                if (canConnect)
                {
                    return Ok(new { success = true, message = "Database connection successful" });
                }
                else
                {
                    return Ok(new { success = false, message = "Cannot connect to database" });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Database connection test failed");
                return Ok(new { success = false, message = ex.Message });
            }
        }

        [HttpDelete]
        [Route("api/admin/settings")]
        public async Task<IActionResult> DeleteAllSettings()
        {
            try
            {
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized();
                }

                var allSettings = await _context.SystemSettings.ToListAsync();
                _context.SystemSettings.RemoveRange(allSettings);
                await _context.SaveChangesAsync();

                _logger.LogInformation("All settings deleted by user {UserId}", userId);
                return Ok(new { success = true, message = "All settings deleted" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting settings");
                return StatusCode(500, new { message = "An error occurred" });
            }
        }

        private string DetermineCategory(string key)
        {
            if (key.Contains("db", StringComparison.OrdinalIgnoreCase) || 
                key.Contains("database", StringComparison.OrdinalIgnoreCase) ||
                key.Contains("connection", StringComparison.OrdinalIgnoreCase))
                return "Database";
            
            if (key.Contains("sync", StringComparison.OrdinalIgnoreCase))
                return "Sync";
            
            if (key.Contains("notification", StringComparison.OrdinalIgnoreCase) || 
                key.Contains("email", StringComparison.OrdinalIgnoreCase) ||
                key.Contains("smtp", StringComparison.OrdinalIgnoreCase))
                return "Notifications";
            
            if (key.Contains("security", StringComparison.OrdinalIgnoreCase) || 
                key.Contains("password", StringComparison.OrdinalIgnoreCase) ||
                key.Contains("session", StringComparison.OrdinalIgnoreCase))
                return "Security";
            
            return "General";
        }

        // Frontend Views
        public IActionResult Projects()
        {
            var model = new CreateProjectViewModel();
            return View(model);
        }

        public IActionResult Events()
        {
            return View();
        }

        public IActionResult Samples()
        {
            return View();
        }

        public IActionResult Sync()
        {
            return View();
        }

        public IActionResult Users()
        {
            return View();
        }

        public IActionResult Reports()
        {
            return View();
        }

        public IActionResult Notifications()
        {
            return View();
        }

        public IActionResult Settings()
        {
            return View();
        }

        // Project CRUD Operations
        [HttpGet]
        public async Task<IActionResult> CreateProject()
        {
            var model = new CreateProjectViewModel();
            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateProject(CreateProjectViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please correct the errors and try again.";
                return View(model);
            }

            try
            {
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(userId))
                {
                    return Unauthorized();
                }

                var project = new Project
                {
                    Title = model.Title,
                    Description = model.Description,
                    Objectives = model.Objectives,
                    StartDate = model.StartDate,
                    EndDate = model.EndDate,
                    Status = model.Status,
                    Location = model.Location,
                    CreatedBy = userId,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Projects.Add(project);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Project created: {ProjectId} by user {UserId}", project.ProjectId, userId);
                TempData["SuccessMessage"] = "Project created successfully!";
                return RedirectToAction(nameof(Projects));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating project");
                TempData["ErrorMessage"] = "An error occurred while creating the project. Please try again.";
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> EditProject(Guid id)
        {
            var project = await _context.Projects.FindAsync(id);
            if (project == null)
            {
                TempData["ErrorMessage"] = "Project not found.";
                return RedirectToAction(nameof(Projects));
            }

            var model = new EditProjectViewModel
            {
                ProjectId = project.ProjectId,
                Title = project.Title,
                Description = project.Description,
                Objectives = project.Objectives,
                StartDate = project.StartDate,
                EndDate = project.EndDate,
                Status = project.Status,
                Location = project.Location
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditProject(EditProjectViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please correct the errors and try again.";
                return View(model);
            }

            try
            {
                var project = await _context.Projects.FindAsync(model.ProjectId);
                if (project == null)
                {
                    TempData["ErrorMessage"] = "Project not found.";
                    return RedirectToAction(nameof(Projects));
                }

                project.Title = model.Title;
                project.Description = model.Description;
                project.Objectives = model.Objectives;
                project.StartDate = model.StartDate;
                project.EndDate = model.EndDate;
                project.Status = model.Status;
                project.Location = model.Location;
                project.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                _logger.LogInformation("Project updated: {ProjectId}", model.ProjectId);
                TempData["SuccessMessage"] = "Project updated successfully!";
                return RedirectToAction(nameof(Projects));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating project {ProjectId}", model.ProjectId);
                TempData["ErrorMessage"] = "An error occurred while updating the project. Please try again.";
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteProject(Guid id)
        {
            try
            {
                var project = await _context.Projects.FindAsync(id);
                if (project == null)
                {
                    TempData["ErrorMessage"] = "Project not found.";
                    return RedirectToAction(nameof(Projects));
                }

                _context.Projects.Remove(project);
                await _context.SaveChangesAsync();

                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                _logger.LogInformation("Project deleted: {ProjectId} by user {UserId}", id, userId);
                TempData["SuccessMessage"] = "Project deleted successfully!";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting project {ProjectId}", id);
                TempData["ErrorMessage"] = "An error occurred while deleting the project. Please try again.";
            }

            return RedirectToAction(nameof(Projects));
        }

        [HttpGet]
        public async Task<IActionResult> ViewProject(Guid id)
        {
            var project = await _context.Projects
                .Include(p => p.CreatedByUser)
                .Include(p => p.Events)
                .Include(p => p.Samples)
                .FirstOrDefaultAsync(p => p.ProjectId == id);

            if (project == null)
            {
                TempData["ErrorMessage"] = "Project not found.";
                return RedirectToAction(nameof(Projects));
            }

            return View(project);
        }

        // User CRUD Operations
        [HttpGet]
        public IActionResult CreateUser()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateUser(CreateUserViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please correct the errors and try again.";
                return View(model);
            }

            try
            {
                // Note: User creation should go through UserManager for password hashing
                // This is a simplified version - in production, use UserManager
                TempData["ErrorMessage"] = "User creation via UserManager not implemented in MVC. Use API endpoint.";
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating user");
                TempData["ErrorMessage"] = "An error occurred while creating the user. Please try again.";
                return View(model);
            }
        }

        [HttpGet]
        public async Task<IActionResult> EditUser(string id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                TempData["ErrorMessage"] = "User not found.";
                return RedirectToAction(nameof(Users));
            }

            var model = new EditUserViewModel
            {
                Id = user.Id,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Email = user.Email ?? string.Empty,
                Phone = user.Phone,
                Role = user.Role,
                IsActive = user.IsActive
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> EditUser(EditUserViewModel model)
        {
            if (!ModelState.IsValid)
            {
                TempData["ErrorMessage"] = "Please correct the errors and try again.";
                return View(model);
            }

            try
            {
                var user = await _context.Users.FindAsync(model.Id);
                if (user == null)
                {
                    TempData["ErrorMessage"] = "User not found.";
                    return RedirectToAction(nameof(Users));
                }

                user.FirstName = model.FirstName;
                user.LastName = model.LastName;
                user.Phone = model.Phone;
                user.Role = model.Role;
                user.IsActive = model.IsActive;

                await _context.SaveChangesAsync();

                _logger.LogInformation("User updated: {UserId}", model.Id);
                TempData["SuccessMessage"] = "User updated successfully!";
                return RedirectToAction(nameof(Users));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user {UserId}", model.Id);
                TempData["ErrorMessage"] = "An error occurred while updating the user. Please try again.";
                return View(model);
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteUser(string id)
        {
            try
            {
                var user = await _context.Users.FindAsync(id);
                if (user == null)
                {
                    TempData["ErrorMessage"] = "User not found.";
                    return RedirectToAction(nameof(Users));
                }

                _context.Users.Remove(user);
                await _context.SaveChangesAsync();

                _logger.LogInformation("User deleted: {UserId}", id);
                TempData["SuccessMessage"] = "User deleted successfully!";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting user {UserId}", id);
                TempData["ErrorMessage"] = "An error occurred while deleting the user. Please try again.";
            }

            return RedirectToAction(nameof(Users));
        }

        // Sample Operations
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteSample(Guid id)
        {
            try
            {
                var sample = await _context.Samples.FindAsync(id);
                if (sample == null)
                {
                    TempData["ErrorMessage"] = "Sample not found.";
                    return RedirectToAction(nameof(Samples));
                }

                _context.Samples.Remove(sample);
                await _context.SaveChangesAsync();

                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                _logger.LogInformation("Sample deleted: {SampleId} by user {UserId}", id, userId);
                TempData["SuccessMessage"] = "Sample deleted successfully!";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting sample {SampleId}", id);
                TempData["ErrorMessage"] = "An error occurred while deleting the sample. Please try again.";
            }

            return RedirectToAction(nameof(Samples));
        }
    }

    // View Models
    public class CreateProjectViewModel
    {
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string? Description { get; set; }

        [MaxLength(2000)]
        public string? Objectives { get; set; }

        [DataType(DataType.Date)]
        public DateTime? StartDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? EndDate { get; set; }

        public ProjectStatus Status { get; set; } = ProjectStatus.Planning;

        [MaxLength(500)]
        public string? Location { get; set; }
    }

    public class EditProjectViewModel
    {
        public Guid ProjectId { get; set; }

        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string? Description { get; set; }

        [MaxLength(2000)]
        public string? Objectives { get; set; }

        [DataType(DataType.Date)]
        public DateTime? StartDate { get; set; }

        [DataType(DataType.Date)]
        public DateTime? EndDate { get; set; }

        public ProjectStatus Status { get; set; }

        [MaxLength(500)]
        public string? Location { get; set; }
    }

    public class CreateUserViewModel
    {
        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Phone]
        public string? Phone { get; set; }

        [Required]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required]
        public UserRole Role { get; set; } = UserRole.Volunteer;
    }

    public class EditUserViewModel
    {
        public string Id { get; set; } = string.Empty;

        [Required]
        public string FirstName { get; set; } = string.Empty;

        [Required]
        public string LastName { get; set; } = string.Empty;

        [Required]
        [EmailAddress]
        public string Email { get; set; } = string.Empty;

        [Phone]
        public string? Phone { get; set; }

        [Required]
        public UserRole Role { get; set; }

        public bool IsActive { get; set; }
    }
}
