using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WMVCS_ST10484249.Data;

namespace WMVCS_ST10484249.Controllers
{
    public class DemoController : Controller
    {
        private readonly ApplicationDbContext _context;
        private readonly ILogger<DemoController> _logger;

        public DemoController(ApplicationDbContext context, ILogger<DemoController> logger)
        {
            _context = context;
            _logger = logger;
        }

        public IActionResult Index()
        {
            return View();
        }

        public async Task<IActionResult> AdminDashboard()
        {
            try
            {
                var statistics = new
                {
                    totalProjects = await _context.Projects.CountAsync(),
                    activeVolunteers = await _context.Volunteers.CountAsync(),
                    totalSamples = await _context.Samples.CountAsync(),
                    pendingSync = await _context.Samples.CountAsync(s => s.SyncStatus != Models.SyncStatus.Synced),
                    activeProjects = await _context.Projects.CountAsync(p => p.Status == Models.ProjectStatus.Active),
                    completedProjects = await _context.Projects.CountAsync(p => p.Status == Models.ProjectStatus.Completed),
                    totalEvents = await _context.Events.CountAsync(),
                    upcomingEvents = await _context.Events.CountAsync(e => e.EventDate > DateTime.UtcNow)
                };

                ViewBag.Statistics = statistics;
                return View();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error loading demo admin dashboard");
                ViewBag.Statistics = new
                {
                    totalProjects = 0,
                    activeVolunteers = 0,
                    totalSamples = 0,
                    pendingSync = 0,
                    activeProjects = 0,
                    completedProjects = 0,
                    totalEvents = 0,
                    upcomingEvents = 0
                };
                return View();
            }
        }
    }
}
