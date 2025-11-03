using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using WMVCS_ST10484249.Models;
using WMVCS_ST10484249.Models.DTOs;

namespace WMVCS_ST10484249.Services
{
    /// <summary>
    /// Service for handling different response types based on client type
    /// </summary>
    public class ResponseService : IResponseService
    {
        private readonly ILogger<ResponseService> _logger;
        private readonly UserManager<ApplicationUser> _userManager;
        private readonly SignInManager<ApplicationUser> _signInManager;
        private readonly IHttpContextAccessor _httpContextAccessor;

        public ResponseService(
            ILogger<ResponseService> logger,
            UserManager<ApplicationUser> userManager,
            SignInManager<ApplicationUser> signInManager,
            IHttpContextAccessor httpContextAccessor)
        {
            _logger = logger;
            _userManager = userManager;
            _signInManager = signInManager;
            _httpContextAccessor = httpContextAccessor;
        }

        public async Task<IActionResult> CreateLoginResponse(ClientType clientType, LoginResponse loginResponse, string? returnUrl = null)
        {
            _logger.LogInformation("Creating login response for client type: {ClientType}", clientType);

            return clientType switch
            {
                ClientType.WebBrowser => await CreateWebLoginResponse(loginResponse, returnUrl),
                ClientType.MobileApp => CreateMobileLoginResponse(loginResponse),
                ClientType.ApiClient => CreateApiLoginResponse(loginResponse),
                _ => CreateApiLoginResponse(loginResponse) // Default to API response
            };
        }

        public IActionResult CreateErrorResponse(ClientType clientType, string message, int statusCode = 400)
        {
            _logger.LogWarning("Creating error response for client type: {ClientType}, Message: {Message}", clientType, message);

            return clientType switch
            {
                ClientType.WebBrowser => CreateWebErrorResponse(message, statusCode),
                ClientType.MobileApp => CreateMobileErrorResponse(message, statusCode),
                ClientType.ApiClient => CreateApiErrorResponse(message, statusCode),
                _ => CreateApiErrorResponse(message, statusCode) // Default to API response
            };
        }

        public IActionResult CreateSuccessResponse(ClientType clientType, object data, string? redirectUrl = null)
        {
            _logger.LogInformation("Creating success response for client type: {ClientType}", clientType);

            return clientType switch
            {
                ClientType.WebBrowser => CreateWebSuccessResponse(data, redirectUrl),
                ClientType.MobileApp => CreateMobileSuccessResponse(data),
                ClientType.ApiClient => CreateApiSuccessResponse(data),
                _ => CreateApiSuccessResponse(data) // Default to API response
            };
        }

        #region Web Browser Responses

        private async Task<IActionResult> CreateWebLoginResponse(LoginResponse loginResponse, string? returnUrl)
        {
            // For web browsers, we need to sign them in for web session authentication
            var redirectUrl = !string.IsNullOrEmpty(returnUrl) && IsLocalUrl(returnUrl) 
                ? returnUrl 
                : DetermineWebRedirectUrl(loginResponse.User);

            _logger.LogInformation("Returning web login response with redirect URL: {RedirectUrl}", redirectUrl);
            
            // Sign in the user for web session authentication
            await SignInUserForWebSession(loginResponse.User);
            
            // Return an HTML page with success message and proper authentication
            var html = GenerateWebLoginSuccessPage(loginResponse, redirectUrl);
            return new ContentResult
            {
                Content = html,
                ContentType = "text/html"
            };
        }

        private IActionResult CreateWebErrorResponse(string message, int statusCode)
        {
            // For web browsers, return HTML error page
            var html = GenerateWebErrorPage(message, statusCode);
            return new ContentResult
            {
                Content = html,
                ContentType = "text/html",
                StatusCode = statusCode
            };
        }

        private IActionResult CreateWebSuccessResponse(object data, string? redirectUrl)
        {
            if (!string.IsNullOrEmpty(redirectUrl))
            {
                return new RedirectResult(redirectUrl);
            }

            // Return JSON for AJAX requests, otherwise redirect to dashboard
            return new JsonResult(new { success = true, data });
        }

        #endregion

        #region Mobile App Responses

        private IActionResult CreateMobileLoginResponse(LoginResponse loginResponse)
        {
            // For mobile apps, return JSON with additional mobile-specific data
            var mobileResponse = new
            {
                loginResponse.AccessToken,
                loginResponse.RefreshToken,
                loginResponse.ExpiresAt,
                User = new
                {
                    loginResponse.User.Id,
                    loginResponse.User.FirstName,
                    loginResponse.User.LastName,
                    loginResponse.User.Email,
                    loginResponse.User.Phone,
                    loginResponse.User.Role,
                    loginResponse.User.IsActive,
                    loginResponse.User.CreatedAt,
                    loginResponse.User.LastLoginAt
                },
                // Mobile-specific fields
                Platform = "mobile",
                ClientType = "mobile-app",
                Timestamp = DateTime.UtcNow
            };

            _logger.LogInformation("Returning mobile login response for user: {Email}", loginResponse.User.Email);
            return new JsonResult(mobileResponse);
        }

        private IActionResult CreateMobileErrorResponse(string message, int statusCode)
        {
            var mobileErrorResponse = new
            {
                error = true,
                message,
                statusCode,
                platform = "mobile",
                clientType = "mobile-app",
                timestamp = DateTime.UtcNow
            };

            return new JsonResult(mobileErrorResponse) { StatusCode = statusCode };
        }

        private IActionResult CreateMobileSuccessResponse(object data)
        {
            var mobileResponse = new
            {
                success = true,
                data,
                platform = "mobile",
                clientType = "mobile-app",
                timestamp = DateTime.UtcNow
            };

            return new JsonResult(mobileResponse);
        }

        #endregion

        #region API Client Responses

        private IActionResult CreateApiLoginResponse(LoginResponse loginResponse)
        {
            // For API clients, return standard JSON response
            _logger.LogInformation("Returning API login response for user: {Email}", loginResponse.User.Email);
            return new JsonResult(loginResponse);
        }

        private IActionResult CreateApiErrorResponse(string message, int statusCode)
        {
            var apiErrorResponse = new
            {
                error = true,
                message,
                statusCode,
                timestamp = DateTime.UtcNow
            };

            return new JsonResult(apiErrorResponse) { StatusCode = statusCode };
        }

        private IActionResult CreateApiSuccessResponse(object data)
        {
            return new JsonResult(data);
        }

        #endregion

        #region Helper Methods

        private string DetermineWebRedirectUrl(UserInfo user)
        {
            // Determine redirect URL based on user role
            return user.Role switch
            {
                UserRole.Admin => "/Admin/Dashboard",
                UserRole.ProjectManager => "/Admin/Dashboard",
                UserRole.FieldOfficer => "/Mobile/SampleEntry",
                UserRole.Volunteer => "/Mobile/SampleEntry",
                _ => "/"
            };
        }

        private bool IsLocalUrl(string url)
        {
            // Basic URL validation - in production, use more robust validation
            return !string.IsNullOrEmpty(url) && 
                   (url.StartsWith("/") || url.StartsWith("~/"));
        }

        private string GenerateWebErrorPage(string message, int statusCode)
        {
            var statusText = statusCode switch
            {
                400 => "Bad Request",
                401 => "Unauthorized",
                403 => "Forbidden",
                404 => "Not Found",
                500 => "Internal Server Error",
                _ => "Error"
            };

            return $@"
<!DOCTYPE html>
<html lang=""en"">
<head>
    <meta charset=""utf-8"" />
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"" />
    <title>WMVCS - {statusText}</title>
    <style>
        body {{
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            background: linear-gradient(135deg, #ff6b6b 0%, #ee5a24 100%);
            margin: 0;
            padding: 0;
            min-height: 100vh;
            display: flex;
            align-items: center;
            justify-content: center;
        }}
        .container {{
            background: white;
            border-radius: 10px;
            box-shadow: 0 15px 35px rgba(0, 0, 0, 0.1);
            padding: 40px;
            max-width: 500px;
            width: 90%;
            text-align: center;
        }}
        .error-icon {{
            color: #dc3545;
            font-size: 4rem;
            margin-bottom: 20px;
        }}
        h1 {{
            color: #333;
            margin-bottom: 10px;
            font-size: 2rem;
        }}
        .error-code {{
            background: #f8d7da;
            color: #721c24;
            padding: 10px 20px;
            border-radius: 5px;
            display: inline-block;
            margin: 10px 0;
            font-weight: bold;
        }}
        .error-message {{
            background: #f8f9fa;
            border-radius: 8px;
            padding: 20px;
            margin: 20px 0;
            text-align: left;
            border-left: 4px solid #dc3545;
        }}
        .btn {{
            background: #007bff;
            color: white;
            border: none;
            padding: 12px 30px;
            border-radius: 5px;
            font-size: 1rem;
            cursor: pointer;
            text-decoration: none;
            display: inline-block;
            margin: 10px;
            transition: background-color 0.3s;
        }}
        .btn:hover {{
            background: #0056b3;
        }}
        .btn-secondary {{
            background: #6c757d;
        }}
        .btn-secondary:hover {{
            background: #545b62;
        }}
    </style>
</head>
<body>
    <div class=""container"">
        <div class=""error-icon"">⚠</div>
        <h1>{statusText}</h1>
        <div class=""error-code"">HTTP {statusCode}</div>
        
        <div class=""error-message"">
            <strong>Error Details:</strong><br>
            {message}
        </div>

        <a href=""/Auth/Login"" class=""btn"">Go to Login</a>
        <a href=""/"" class=""btn btn-secondary"">Go Home</a>
        <a href=""/api/auth"" class=""btn"">API Documentation</a>
    </div>
</body>
</html>";
        }

        private async Task SignInUserForWebSession(UserInfo userInfo)
        {
            try
            {
                // Find the user in the database
                var user = await _userManager.FindByEmailAsync(userInfo.Email);
                if (user != null)
                {
                    // Sign in the user for web session authentication
                    await _signInManager.SignInAsync(user, isPersistent: false);
                    _logger.LogInformation("User signed in for web session: {Email}", userInfo.Email);
                }
                else
                {
                    _logger.LogWarning("User not found for web session sign-in: {Email}", userInfo.Email);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error signing in user for web session: {Email}", userInfo.Email);
            }
        }

        private string GenerateWebLoginSuccessPage(LoginResponse loginResponse, string redirectUrl)
        {
            var user = loginResponse.User;
            var roleName = user.Role switch
            {
                UserRole.Admin => "Administrator",
                UserRole.ProjectManager => "Project Manager",
                UserRole.FieldOfficer => "Field Officer",
                UserRole.Volunteer => "Volunteer",
                _ => "User"
            };

            return $@"
<!DOCTYPE html>
<html lang=""en"">
<head>
    <meta charset=""utf-8"" />
    <meta name=""viewport"" content=""width=device-width, initial-scale=1.0"" />
    <title>WMVCS - Login Successful</title>
    <style>
        body {{
            font-family: 'Segoe UI', Tahoma, Geneva, Verdana, sans-serif;
            background: linear-gradient(135deg, #667eea 0%, #764ba2 100%);
            margin: 0;
            padding: 0;
            min-height: 100vh;
            display: flex;
            align-items: center;
            justify-content: center;
        }}
        .container {{
            background: white;
            border-radius: 10px;
            box-shadow: 0 15px 35px rgba(0, 0, 0, 0.1);
            padding: 40px;
            max-width: 500px;
            width: 90%;
            text-align: center;
        }}
        .success-icon {{
            color: #28a745;
            font-size: 4rem;
            margin-bottom: 20px;
        }}
        h1 {{
            color: #333;
            margin-bottom: 10px;
            font-size: 2rem;
        }}
        .user-info {{
            background: #f8f9fa;
            border-radius: 8px;
            padding: 20px;
            margin: 20px 0;
            text-align: left;
        }}
        .user-info h3 {{
            margin-top: 0;
            color: #495057;
        }}
        .user-detail {{
            display: flex;
            justify-content: space-between;
            margin: 10px 0;
            padding: 5px 0;
            border-bottom: 1px solid #e9ecef;
        }}
        .user-detail:last-child {{
            border-bottom: none;
        }}
        .label {{
            font-weight: bold;
            color: #6c757d;
        }}
        .value {{
            color: #495057;
        }}
        .btn {{
            background: #007bff;
            color: white;
            border: none;
            padding: 12px 30px;
            border-radius: 5px;
            font-size: 1rem;
            cursor: pointer;
            text-decoration: none;
            display: inline-block;
            margin: 10px;
            transition: background-color 0.3s;
        }}
        .btn:hover {{
            background: #0056b3;
        }}
        .btn-success {{
            background: #28a745;
        }}
        .btn-success:hover {{
            background: #1e7e34;
        }}
        .warning {{
            background: #fff3cd;
            border: 1px solid #ffeaa7;
            color: #856404;
            padding: 15px;
            border-radius: 5px;
            margin: 20px 0;
        }}
        .api-info {{
            background: #e7f3ff;
            border: 1px solid #b3d9ff;
            color: #004085;
            padding: 15px;
            border-radius: 5px;
            margin: 20px 0;
            font-size: 0.9rem;
        }}
    </style>
</head>
<body>
    <div class=""container"">
        <div class=""success-icon"">✓</div>
        <h1>Login Successful!</h1>
        <p>Welcome back, {user.FirstName} {user.LastName}!</p>
        
        <div class=""user-info"">
            <h3>User Information</h3>
            <div class=""user-detail"">
                <span class=""label"">Name:</span>
                <span class=""value"">{user.FirstName} {user.LastName}</span>
            </div>
            <div class=""user-detail"">
                <span class=""label"">Email:</span>
                <span class=""value"">{user.Email}</span>
            </div>
            <div class=""user-detail"">
                <span class=""label"">Role:</span>
                <span class=""value"">{roleName}</span>
            </div>
            <div class=""user-detail"">
                <span class=""label"">Status:</span>
                <span class=""value"">{(user.IsActive ? "Active" : "Inactive")}</span>
            </div>
        </div>

        <div class=""warning"">
            <strong>Note:</strong> You've logged in via API. For full web application access, please use the web login form.
        </div>

        <div class=""api-info"">
            <strong>API Response:</strong><br>
            • Access Token: Available for API calls<br>
            • Expires: {loginResponse.ExpiresAt:yyyy-MM-dd HH:mm:ss} UTC<br>
            • Client Type: Web Browser (Detected)
        </div>

        <a href=""{redirectUrl}"" class=""btn btn-success"">Continue to Dashboard</a>
        <a href=""/Auth/Login"" class=""btn"">Use Web Login Form</a>
        <a href=""/api/auth"" class=""btn"">API Documentation</a>
    </div>

    <script>
        // Auto-redirect after 10 seconds if user doesn't click anything
        setTimeout(function() {{
            window.location.href = '{redirectUrl}';
        }}, 10000);
    </script>
</body>
</html>";
        }

        #endregion
    }
}
