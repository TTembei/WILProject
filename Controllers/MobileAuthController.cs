using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using WMVCS_ST10484249.Models.DTOs;
using WMVCS_ST10484249.Services;

namespace WMVCS_ST10484249.Controllers
{
    /// <summary>
    /// Controller specifically for mobile app authentication
    /// </summary>
    [ApiController]
    [Route("mobile/[controller]")]
    public class MobileAuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly IClientDetectionService _clientDetectionService;
        private readonly IResponseService _responseService;
        private readonly ILogger<MobileAuthController> _logger;

        public MobileAuthController(
            IAuthService authService,
            IClientDetectionService clientDetectionService,
            IResponseService responseService,
            ILogger<MobileAuthController> logger)
        {
            _authService = authService;
            _clientDetectionService = clientDetectionService;
            _responseService = responseService;
            _logger = logger;
        }

        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            try
            {
                _logger.LogInformation("Mobile login attempt for email: {Email}", request.Email);

                if (!ModelState.IsValid)
                {
                    return _responseService.CreateErrorResponse(ClientType.MobileApp, "Invalid request data", 400);
                }

                var result = await _authService.LoginAsync(request);
                
                // Always return mobile-optimized response
                return await _responseService.CreateLoginResponse(ClientType.MobileApp, result);
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning("Mobile login failed for {Email}: {Error}", request.Email, ex.Message);
                return _responseService.CreateErrorResponse(ClientType.MobileApp, ex.Message, 401);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during mobile login for {Email}", request.Email);
                return _responseService.CreateErrorResponse(ClientType.MobileApp, "An error occurred during login", 500);
            }
        }

        [HttpPost("register")]
        public async Task<IActionResult> Register([FromBody] RegisterRequest request)
        {
            try
            {
                _logger.LogInformation("Mobile registration attempt for email: {Email}", request.Email);

                if (!ModelState.IsValid)
                {
                    return _responseService.CreateErrorResponse(ClientType.MobileApp, "Invalid request data", 400);
                }

                var result = await _authService.RegisterAsync(request);
                
                // Return mobile-optimized response
                return _responseService.CreateSuccessResponse(ClientType.MobileApp, result);
            }
            catch (InvalidOperationException ex)
            {
                _logger.LogWarning("Mobile registration failed for {Email}: {Error}", request.Email, ex.Message);
                return _responseService.CreateErrorResponse(ClientType.MobileApp, ex.Message, 400);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during mobile registration for {Email}", request.Email);
                return _responseService.CreateErrorResponse(ClientType.MobileApp, "An error occurred during registration", 500);
            }
        }

        [HttpPost("refresh")]
        public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest request)
        {
            try
            {
                _logger.LogInformation("Mobile token refresh attempt");

                if (!ModelState.IsValid)
                {
                    return _responseService.CreateErrorResponse(ClientType.MobileApp, "Invalid request data", 400);
                }

                var result = await _authService.RefreshTokenAsync(request);
                
                return _responseService.CreateSuccessResponse(ClientType.MobileApp, result);
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning("Mobile token refresh failed: {Error}", ex.Message);
                return _responseService.CreateErrorResponse(ClientType.MobileApp, ex.Message, 401);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during mobile token refresh");
                return _responseService.CreateErrorResponse(ClientType.MobileApp, "An error occurred during token refresh", 500);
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
                    return _responseService.CreateErrorResponse(ClientType.MobileApp, "User not found", 401);
                }

                var userInfo = await _authService.GetUserInfoAsync(userId);
                
                return _responseService.CreateSuccessResponse(ClientType.MobileApp, userInfo);
            }
            catch (UnauthorizedAccessException ex)
            {
                _logger.LogWarning("Mobile get user info failed: {Error}", ex.Message);
                return _responseService.CreateErrorResponse(ClientType.MobileApp, ex.Message, 401);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting mobile user info");
                return _responseService.CreateErrorResponse(ClientType.MobileApp, "An error occurred", 500);
            }
        }

        [HttpPost("logout")]
        [Authorize]
        public async Task<IActionResult> Logout([FromBody] RefreshTokenRequest request)
        {
            try
            {
                var userId = User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
                if (userId == null)
                {
                    return _responseService.CreateErrorResponse(ClientType.MobileApp, "User not found", 401);
                }

                await _authService.LogoutAsync(userId, request.RefreshToken);
                
                _logger.LogInformation("Mobile user logged out: {UserId}", userId);
                return _responseService.CreateSuccessResponse(ClientType.MobileApp, new { success = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during mobile logout");
                return _responseService.CreateErrorResponse(ClientType.MobileApp, "An error occurred during logout", 500);
            }
        }

        [HttpGet("info")]
        public IActionResult GetMobileApiInfo()
        {
            var mobileInfo = new
            {
                message = "WMVCS Mobile API",
                version = "1.0",
                platform = "mobile",
                endpoints = new
                {
                    login = new
                    {
                        method = "POST",
                        url = "/mobile/MobileAuth/login",
                        description = "Authenticate mobile user and get JWT token",
                        body = new { email = "string", password = "string" },
                        example = new { email = "admin@wmvcs.com", password = "Admin@123" }
                    },
                    register = new
                    {
                        method = "POST",
                        url = "/mobile/MobileAuth/register",
                        description = "Register new mobile user",
                        body = new { email = "string", password = "string", firstName = "string", lastName = "string" }
                    },
                    me = new
                    {
                        method = "GET",
                        url = "/mobile/MobileAuth/me",
                        description = "Get current mobile user info (requires Authorization header)",
                        headers = new { Authorization = "Bearer <token>" }
                    },
                    refresh = new
                    {
                        method = "POST",
                        url = "/mobile/MobileAuth/refresh",
                        description = "Refresh mobile user token",
                        body = new { refreshToken = "string" }
                    }
                },
                mobileFeatures = new
                {
                    offlineSupport = true,
                    syncCapability = true,
                    pushNotifications = true,
                    locationServices = true
                }
            };

            return Ok(mobileInfo);
        }
    }
}
