using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;
using WMVCS_ST10484249.Models;
using WMVCS_ST10484249.Services;

namespace WMVCS_ST10484249.Controllers
{
    /// <summary>
    /// Controller for web-based authentication (forms, redirects, etc.)
    /// </summary>
    [Route("WebAuth")]
    public class WebAuthController : Controller
    {
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IClientDetectionService _clientDetectionService;
        private readonly IResponseService _responseService;
        private readonly ILogger<WebAuthController> _logger;

        public WebAuthController(
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IClientDetectionService clientDetectionService,
            IResponseService responseService,
            ILogger<WebAuthController> logger)
        {
            _userManager = userManager;
            _signInManager = signInManager;
            _clientDetectionService = clientDetectionService;
            _responseService = responseService;
            _logger = logger;
        }

        [HttpGet]
        [Route("Login")]
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [Route("Login")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (ModelState.IsValid)
            {
                var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);
                if (result.Succeeded)
                {
                    _logger.LogInformation("User logged in via web interface: {Email}", model.Email);
                    return RedirectToLocal(returnUrl);
                }
                else
                {
                    ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                    return View(model);
                }
            }

            return View(model);
        }

        [HttpGet]
        [Route("Register")]
        public IActionResult Register(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        [HttpPost]
        [Route("Register")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterViewModel model, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            if (ModelState.IsValid)
            {
                var user = new ApplicationUser
                {
                    UserName = model.Email,
                    Email = model.Email,
                    FirstName = model.FirstName,
                    LastName = model.LastName,
                    Role = UserRole.Volunteer,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                var result = await _userManager.CreateAsync(user, model.Password);
                if (result.Succeeded)
                {
                    // Add user to the Identity role
                    await _userManager.AddToRoleAsync(user, user.Role.ToString());
                    
                    _logger.LogInformation("User created a new account with password: {Email}", model.Email);
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    return RedirectToLocal(returnUrl);
                }

                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.Description);
                }
            }

            return View(model);
        }

        [HttpPost]
        [Route("Logout")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            await _signInManager.SignOutAsync();
            _logger.LogInformation("User logged out via web interface.");
            return RedirectToAction(nameof(HomeController.Index), "Home");
        }

        /// <summary>
        /// Universal login endpoint that detects client type and responds appropriately
        /// </summary>
        [HttpPost]
        [Route("UniversalLogin")]
        public async Task<IActionResult> UniversalLogin([FromForm] LoginViewModel model, [FromQuery] string? returnUrl = null)
        {
            try
            {
                // Detect client type
                var clientType = _clientDetectionService.DetectClientType(Request);
                _logger.LogInformation("Universal login request from client type: {ClientType}", clientType);

                if (clientType == ClientType.WebBrowser)
                {
                    // For web browsers, use traditional form authentication
                    if (ModelState.IsValid)
                    {
                        var result = await _signInManager.PasswordSignInAsync(model.Email, model.Password, model.RememberMe, lockoutOnFailure: false);
                        if (result.Succeeded)
                        {
                            _logger.LogInformation("User logged in via universal login (web): {Email}", model.Email);
                            return RedirectToLocal(returnUrl);
                        }
                        else
                        {
                            ModelState.AddModelError(string.Empty, "Invalid login attempt.");
                            return View("Login", model);
                        }
                    }
                    return View("Login", model);
                }
                else
                {
                    // For mobile/API clients, redirect to API endpoint
                    return RedirectToAction("Login", "Auth", new { returnUrl });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in universal login");
                return _responseService.CreateErrorResponse(
                    _clientDetectionService.DetectClientType(Request), 
                    "An error occurred during login", 
                    500);
            }
        }

        private IActionResult RedirectToLocal(string? returnUrl)
        {
            if (Url.IsLocalUrl(returnUrl))
            {
                return Redirect(returnUrl);
            }
            else
            {
                // Determine redirect based on user role
                var user = _userManager.GetUserAsync(User).Result;
                if (user != null)
                {
                    return user.Role switch
                    {
                        UserRole.Admin => RedirectToAction("Dashboard", "Admin"),
                        UserRole.ProjectManager => RedirectToAction("Dashboard", "Admin"),
                        UserRole.FieldOfficer => RedirectToAction("SampleEntry", "Mobile"),
                        UserRole.Volunteer => RedirectToAction("SampleEntry", "Mobile"),
                        _ => RedirectToAction(nameof(HomeController.Index), "Home")
                    };
                }
                return RedirectToAction(nameof(HomeController.Index), "Home");
            }
        }
    }
}
