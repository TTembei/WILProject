using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WMVCS_ST10484249.Data;
using WMVCS_ST10484249.Models;

namespace WMVCS_ST10484249.Controllers
{
    [Authorize]
    public class MobileController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<MobileController> _logger;

        public MobileController(ApplicationDbContext context, ILogger<MobileController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IActionResult SampleEntry()
        {
            return View();
        }

        public async Task<IActionResult> MySamples()
        {
            try
            {
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (userId == null)
                {
                    return Unauthorized();
                }

                var volunteer = await _context.Volunteers
                    .FirstOrDefaultAsync(v => v.UserId == userId);

                if (volunteer == null)
                {
                    return View("Error", new ErrorViewModel { RequestId = "Volunteer profile not found" });
                }

                var samples = await _context.Samples
                    .Include(s => s.Project)
                    .Where(s => s.VolunteerId == volunteer.VolunteerId)
                    .OrderByDescending(s => s.Timestamp)
                    .Take(50)
                    .Select(s => new
                    {
                        s.SampleId,
                        s.Project.Title,
                        s.Timestamp,
                        s.PH,
                        s.Temperature,
                        s.Turbidity,
                        s.Conductivity,
                        s.Notes,
                        s.SyncStatus,
                        s.CreatedAt
                    })
                    .ToListAsync();

                return View(samples);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading user samples");
                return View("Error", new ErrorViewModel { RequestId = "An error occurred" });
            }
        }

        public async Task<IActionResult> Events()
        {
            try
            {
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (userId == null)
                {
                    return Unauthorized();
                }

                var volunteer = await _context.Volunteers
                    .FirstOrDefaultAsync(v => v.UserId == userId);

                if (volunteer == null)
                {
                    return View("Error", new ErrorViewModel { RequestId = "Volunteer profile not found" });
                }

                var events = await _context.Events
                    .Include(e => e.Project)
                    .Include(e => e.Attendances)
                    .Where(e => e.EventDate >= DateTime.UtcNow.AddDays(-7)) // Show events from last week onwards
                    .OrderBy(e => e.EventDate)
                    .Take(20)
                    .Select(e => new
                    {
                        e.EventId,
                        e.Title,
                        e.Description,
                        e.EventDate,
                        e.MeetPoint,
                        e.Status,
                        ProjectTitle = e.Project.Title,
                        IsRegistered = e.Attendances.Any(a => a.VolunteerId == volunteer.VolunteerId),
                        AttendanceCount = e.Attendances.Count
                    })
                    .ToListAsync();

                return View(events);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading events");
                return View("Error", new ErrorViewModel { RequestId = "An error occurred" });
            }
        }

        public async Task<IActionResult> Profile()
        {
            try
            {
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (userId == null)
                {
                    return Unauthorized();
                }

                var user = await _context.Users
                    .Include(u => u.Volunteers)
                    .FirstOrDefaultAsync(u => u.Id == userId);

                if (user == null)
                {
                    return View("Error", new ErrorViewModel { RequestId = "User not found" });
                }

                var volunteer = user.Volunteers.FirstOrDefault();
                var stats = new
                {
                    TotalSamples = await _context.Samples.CountAsync(s => s.VolunteerId == volunteer!.VolunteerId),
                    TotalEvents = await _context.Attendances.CountAsync(a => a.VolunteerId == volunteer!.VolunteerId),
                    PendingSync = await _context.Samples.CountAsync(s => s.VolunteerId == volunteer!.VolunteerId && s.SyncStatus != SyncStatus.Synced)
                };

                ViewBag.User = user;
                ViewBag.Volunteer = volunteer;
                ViewBag.Stats = stats;

                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading user profile");
                return View("Error", new ErrorViewModel { RequestId = "An error occurred" });
            }
        }

        public IActionResult Sync()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> RegisterForEvent(Guid eventId)
        {
            try
            {
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (userId == null)
                {
                    return Json(new { success = false, message = "Unauthorized" });
                }

                var volunteer = await _context.Volunteers
                    .FirstOrDefaultAsync(v => v.UserId == userId);

                if (volunteer == null)
                {
                    return Json(new { success = false, message = "Volunteer profile not found" });
                }

                // Check if already registered
                var existingAttendance = await _context.Attendances
                    .FirstOrDefaultAsync(a => a.EventId == eventId && a.VolunteerId == volunteer.VolunteerId);

                if (existingAttendance != null)
                {
                    return Json(new { success = false, message = "Already registered for this event" });
                }

                var attendance = new Attendance
                {
                    EventId = eventId,
                    VolunteerId = volunteer.VolunteerId,
                    Status = AttendanceStatus.Registered,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Attendances.Add(attendance);
                await _context.SaveChangesAsync();

                _logger.LogInformation("User {UserId} registered for event {EventId}", userId, eventId);

                return Json(new { success = true, message = "Successfully registered for event" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error registering for event {EventId}", eventId);
                return Json(new { success = false, message = "An error occurred" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CheckIn(Guid eventId, double? latitude = null, double? longitude = null)
        {
            try
            {
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (userId == null)
                {
                    return Json(new { success = false, message = "Unauthorized" });
                }

                var volunteer = await _context.Volunteers
                    .FirstOrDefaultAsync(v => v.UserId == userId);

                if (volunteer == null)
                {
                    return Json(new { success = false, message = "Volunteer profile not found" });
                }

                var attendance = await _context.Attendances
                    .FirstOrDefaultAsync(a => a.EventId == eventId && a.VolunteerId == volunteer.VolunteerId);

                if (attendance == null)
                {
                    return Json(new { success = false, message = "Not registered for this event" });
                }

                attendance.CheckInTime = DateTime.UtcNow;
                attendance.CheckInLatitude = latitude;
                attendance.CheckInLongitude = longitude;
                attendance.Status = AttendanceStatus.CheckedIn;
                attendance.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                _logger.LogInformation("User {UserId} checked in to event {EventId}", userId, eventId);

                return Json(new { success = true, message = "Successfully checked in" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking in to event {EventId}", eventId);
                return Json(new { success = false, message = "An error occurred" });
            }
        }

        [HttpPost]
        public async Task<IActionResult> CheckOut(Guid eventId, double? latitude = null, double? longitude = null)
        {
            try
            {
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (userId == null)
                {
                    return Json(new { success = false, message = "Unauthorized" });
                }

                var volunteer = await _context.Volunteers
                    .FirstOrDefaultAsync(v => v.UserId == userId);

                if (volunteer == null)
                {
                    return Json(new { success = false, message = "Volunteer profile not found" });
                }

                var attendance = await _context.Attendances
                    .FirstOrDefaultAsync(a => a.EventId == eventId && a.VolunteerId == volunteer.VolunteerId);

                if (attendance == null)
                {
                    return Json(new { success = false, message = "Not registered for this event" });
                }

                if (attendance.Status != AttendanceStatus.CheckedIn)
                {
                    return Json(new { success = false, message = "Must check in before checking out" });
                }

                attendance.CheckOutTime = DateTime.UtcNow;
                attendance.CheckOutLatitude = latitude;
                attendance.CheckOutLongitude = longitude;
                attendance.Status = AttendanceStatus.CheckedOut;
                attendance.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                _logger.LogInformation("User {UserId} checked out of event {EventId}", userId, eventId);

                return Json(new { success = true, message = "Successfully checked out" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error checking out of event {EventId}", eventId);
                return Json(new { success = false, message = "An error occurred" });
            }
        }
    }
}
