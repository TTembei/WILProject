using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WMVCS_ST10484249.Models;
using WMVCS_ST10484249.Models.DTOs;
using WMVCS_ST10484249.Services;

namespace WMVCS_ST10484249.Controllers.Api
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IClientDetectionService _clientDetectionService;
        private readonly IResponseService _responseService;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly ILogger<AuthController> _logger;

        public AuthController(
            IAuthService authService, 
            IClientDetectionService clientDetectionService,
            IResponseService responseService,
            SignInManager<ApplicationUser> signInManager,
            ILogger<AuthController> logger)
        {
            _authService = authService;
            _clientDetectionService = clientDetectionService;
            _responseService = responseService;
            _signInManager = signInManager;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult GetApiInfo()
        {
            return Ok(new
            {
                message = "WMVCS Authentication API",
                version = "1.0",
                endpoints = new
                {
                    login = new
                    {
                        method = "POST",
                        url = "/api/auth/login",
                        description = "Authenticate user and get JWT token",
                        body = new { email = "string", password = "string" },
                        example = new { email = "admin@wmvcs.com", password = "Admin@123" }
                    },
                    register = new
                    {
                        method = "POST",
                        url = "/api/auth/register",
                        description = "Register new user",
                        body = new { email = "string", password = "string", firstName = "string", lastName = "string" }
                    },
                    me = new
                    {
                        method = "GET",
                        url = "/api/auth/me",
                        description = "Get current user info (requires Authorization header)",
                        headers = new { Authorization = "Bearer <token>" }
                    }
                },
                webInterface = new
                {
                    login = "/Auth/Login",
                    register = "/Auth/Register",
                    admin = "/Admin/Dashboard"
                }
            });
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest? jsonRequest, [FromForm] RegisterRequest? formRequest)
        {
            try
            {
                // Try to get request from either JSON body or form data
                var request = jsonRequest ?? formRequest;
                
                if (request == null)
                {
                    return BadRequest(new { 
                        message = "This endpoint requires a POST request with JSON body or form data containing 'email', 'password', 'firstName', and 'lastName' fields.",
                        example = new { email = "user@example.com", password = "Password123", firstName = "John", lastName = "Doe" },
                        contentType = Request.ContentType,
                        method = Request.Method,
                        supportedFormats = new[] { "application/json", "application/x-www-form-urlencoded" }
                    });
                }

                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var result = await _authService.RegisterAsync(request);
                return Ok(result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during registration");
                return StatusCode(500, new { message = "An error occurred during registration" });
            }
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromQuery] string? returnUrl = null)
        {
            try
            {
                // Detect client type
                var clientType = _clientDetectionService.DetectClientType(Request);
                _logger.LogInformation("Login request from client type: {ClientType}", clientType);

                LoginRequest? request = null;
                
                // Try to bind from JSON body first
                if (Request.ContentType?.Contains("application/json") == true)
                {
                    try
                    {
                        using var reader = new StreamReader(Request.Body);
                        var json = await reader.ReadToEndAsync();
                        request = System.Text.Json.JsonSerializer.Deserialize<LoginRequest>(json, new System.Text.Json.JsonSerializerOptions
                        {
                            PropertyNameCaseInsensitive = true
                        });
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning("JSON parsing failed: {Error}", ex.Message);
                        // JSON parsing failed, will try form data
                    }
                }
                
                // Try to bind from form data if JSON didn't work
                if (request == null)
                {
                    try
                    {
                        request = new LoginRequest
                        {
                            Email = Request.Form["email"].FirstOrDefault() ?? "",
                            Password = Request.Form["password"].FirstOrDefault() ?? "",
                            RememberMe = bool.TryParse(Request.Form["rememberMe"].FirstOrDefault(), out var rememberMe) && rememberMe
                        };
                    }
                    catch
                    {
                        // Form binding failed
                    }
                }
                
                // Check if request is null (unsupported content type)
                if (request == null)
                {
                    return _responseService.CreateErrorResponse(
                        clientType, 
                        "This endpoint requires a POST request with JSON body or form data. Use the web login form at /Auth/Login or send a POST request with 'email' and 'password' fields.",
                        400);
                }

                // Log the request for debugging
                _logger.LogInformation("Login attempt for email: {Email}, ContentType: {ContentType}, ClientType: {ClientType}", 
                    request.Email, Request.ContentType, clientType);

                if (!ModelState.IsValid)
                {
                    return _responseService.CreateErrorResponse(clientType, "Invalid request data", 400);
                }

                var result = await _authService.LoginAsync(request);
                
                // Create appropriate response based on client type
                return await _responseService.CreateLoginResponse(clientType, result, returnUrl);
            }
            catch (UnauthorizedAccessException ex)
            {
                var clientType = _clientDetectionService.DetectClientType(Request);
                return _responseService.CreateErrorResponse(clientType, ex.Message, 401);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login");
                var clientType = _clientDetectionService.DetectClientType(Request);
                return _responseService.CreateErrorResponse(clientType, "An error occurred during login", 500);
            }
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var result = await _authService.RefreshTokenAsync(request);
                return Ok(result);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during token refresh");
                return StatusCode(500, new { message = "An error occurred during token refresh" });
            }
        }

        [HttpPost("forgot-password")]
        public async Task<IActionResult> ForgotPassword([FromBody] ForgotPasswordRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var result = await _authService.ForgotPasswordAsync(request);
                return Ok(new { success = result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during forgot password");
                return StatusCode(500, new { message = "An error occurred" });
            }
        }

        [HttpPost("reset-password")]
        public async Task<IActionResult> ResetPassword([FromBody] ResetPasswordRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    return BadRequest(ModelState);
                }

                var result = await _authService.ResetPasswordAsync(request);
                return Ok(new { success = result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during password reset");
                return StatusCode(500, new { message = "An error occurred" });
            }
        }

        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout()
        {
            try
            {
                // Detect client type
                var clientType = _clientDetectionService.DetectClientType(Request);
                
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (userId == null)
                {
                    return Unauthorized();
                }

                // Optional: Try to get refresh token from request body if provided
                string refreshToken = "";
                
                // Only try to read body if Content-Type is set and ContentLength > 0
                if (Request.ContentLength > 0 && Request.ContentType != null)
                {
                    // Try to bind from JSON body
                    if (Request.ContentType.Contains("application/json"))
                    {
                        try
                        {
                            using var reader = new StreamReader(Request.Body);
                            var json = await reader.ReadToEndAsync();
                            if (!string.IsNullOrWhiteSpace(json))
                            {
                                var request = System.Text.Json.JsonSerializer.Deserialize<RefreshTokenRequest>(json, new System.Text.Json.JsonSerializerOptions
                                {
                                    PropertyNameCaseInsensitive = true
                                });
                                refreshToken = request?.RefreshToken ?? "";
                            }
                        }
                        catch (Exception ex)
                        {
                            _logger.LogWarning("JSON parsing failed for logout: {Error}", ex.Message);
                        }
                    }
                    // Try to bind from form data
                    else if (Request.ContentType.Contains("application/x-www-form-urlencoded"))
                    {
                        try
                        {
                            refreshToken = Request.Form["refreshToken"].FirstOrDefault() ?? "";
                        }
                        catch
                        {
                            // Form binding failed
                        }
                    }
                }
                
                await _authService.LogoutAsync(userId, refreshToken);
                
                // For web browsers, sign out from web session and redirect to home page
                if (clientType == ClientType.WebBrowser)
                {
                    await _signInManager.SignOutAsync();
                    return _responseService.CreateSuccessResponse(clientType, new { success = true }, "/");
                }
                
                // For API/Mobile clients, return JSON
                return _responseService.CreateSuccessResponse(clientType, new { success = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during logout");
                var clientType = _clientDetectionService.DetectClientType(Request);
                return _responseService.CreateErrorResponse(clientType, "An error occurred during logout", 500);
            }
        }

        [HttpGet("me")]
        [Authorize]
        public async Task<IActionResult> GetCurrentUser()
        {
            try
            {
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (userId == null)
                {
                    return Unauthorized();
                }

                var userInfo = await _authService.GetUserInfoAsync(userId);
                return Ok(userInfo);
            }
            catch (UnauthorizedAccessException ex)
            {
                return Unauthorized(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting current user");
                return StatusCode(500, new { message = "An error occurred" });
            }
        }

        [HttpPost("change-password")]
        [Authorize]
        public async Task<IActionResult> ChangePassword([FromBody] ChangePasswordRequest request)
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

                var result = await _authService.ChangePasswordAsync(userId, request.CurrentPassword, request.NewPassword);
                return Ok(new { success = result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error changing password");
                return StatusCode(500, new { message = "An error occurred" });
            }
        }

        [HttpPost("enable-2fa")]
        [Authorize]
        public async Task<IActionResult> EnableTwoFactor()
        {
            try
            {
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (userId == null)
                {
                    return Unauthorized();
                }

                var result = await _authService.EnableTwoFactorAsync(userId);
                return Ok(new { success = result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error enabling 2FA");
                return StatusCode(500, new { message = "An error occurred" });
            }
        }

        [HttpPost("disable-2fa")]
        [Authorize]
        public async Task<IActionResult> DisableTwoFactor()
        {
            try
            {
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (userId == null)
                {
                    return Unauthorized();
                }

                var result = await _authService.DisableTwoFactorAsync(userId);
                return Ok(new { success = result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error disabling 2FA");
                return StatusCode(500, new { message = "An error occurred" });
            }
        }

        [HttpPost("debug")]
        public IActionResult DebugRequest()
        {
            var debugInfo = new
            {
                ContentType = Request.ContentType,
                ContentLength = Request.ContentLength,
                Headers = Request.Headers.ToDictionary(h => h.Key, h => h.Value.ToString()),
                Method = Request.Method,
                Path = Request.Path,
                QueryString = Request.QueryString.ToString(),
                HasBody = Request.ContentLength > 0,
                Timestamp = DateTime.UtcNow
            };

            return Ok(debugInfo);
        }

        [HttpPost("debug-any")]
        public IActionResult DebugRequestAny()
        {
            var debugInfo = new
            {
                ContentType = Request.ContentType,
                ContentLength = Request.ContentLength,
                Headers = Request.Headers.ToDictionary(h => h.Key, h => h.Value.ToString()),
                Method = Request.Method,
                Path = Request.Path,
                QueryString = Request.QueryString.ToString(),
                HasBody = Request.ContentLength > 0,
                Timestamp = DateTime.UtcNow
            };

            return Ok(debugInfo);
        }
    }

    public class ChangePasswordRequest
    {
        public string CurrentPassword { get; set; } = string.Empty;
        public string NewPassword { get; set; } = string.Empty;
        public string ConfirmPassword { get; set; } = string.Empty;
    }
}
