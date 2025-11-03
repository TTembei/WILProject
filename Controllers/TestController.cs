using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using WMVCS_ST10484249.Models;

namespace WMVCS_ST10484249.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TestController : ControllerBase
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly ILogger<TestController> _logger;

        public TestController(UserManager<ApplicationUser> userManager, ILogger<TestController> logger)
        {
            _userManager = userManager;
            _logger = logger;
        }

        [HttpGet("auth-status")]
        public async Task<IActionResult> GetAuthStatus()
        {
            var isAuthenticated = User.Identity?.IsAuthenticated ?? false;
            var userName = User.Identity?.Name;
            var claims = User.Claims.Select(c => new { c.Type, c.Value }).ToList();
            var userId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (isAuthenticated)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user != null)
                {
                    var roles = await _userManager.GetRolesAsync(user);
                    return Ok(new
                    {
                        IsAuthenticated = isAuthenticated,
                        UserName = userName,
                        Claims = claims,
                        UserId = userId,
                        User = new
                        {
                            user.Id,
                            user.Email,
                            user.FirstName,
                            user.LastName,
                            user.Role,
                            user.IsActive
                        },
                        Roles = roles
                    });
                }
            }

            return Ok(new
            {
                IsAuthenticated = isAuthenticated,
                UserName = userName,
                Claims = claims,
                UserId = userId
            });
        }

        [HttpGet("test-dashboard")]
        [Authorize(Roles = "Admin,ProjectManager")]
        public IActionResult TestDashboard()
        {
            return Ok(new { message = "Dashboard access successful!", user = User.Identity?.Name });
        }

        [HttpGet("debug-projects-auth")]
        public async Task<IActionResult> DebugProjectsAuth()
        {
            var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            var userRole = User.FindFirst("role")?.Value;
            var user = await _userManager.GetUserAsync(User);
            var roles = user != null ? await _userManager.GetRolesAsync(user) : new List<string>();

            return Ok(new
            {
                UserId = userId,
                UserRoleClaim = userRole,
                UserRoles = roles,
                IsAdmin = roles.Contains("Admin"),
                IsProjectManager = roles.Contains("ProjectManager"),
                CanAccessProjects = roles.Contains("Admin") || roles.Contains("ProjectManager"),
                AllClaims = User.Claims.Select(c => new { c.Type, c.Value }).ToList()
            });
        }
    }
}