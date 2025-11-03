using Microsoft.AspNetCore.Http;

namespace WMVCS_ST10484249.Services
{
    /// <summary>
    /// Service for detecting client types based on HTTP request characteristics
    /// </summary>
    public class ClientDetectionService : IClientDetectionService
    {
        private readonly ILogger<ClientDetectionService> _logger;

        public ClientDetectionService(ILogger<ClientDetectionService> logger)
        {
            _logger = logger;
        }

        public ClientType DetectClientType(HttpRequest request)
        {
            try
            {
                // Priority order: Mobile App > API Client > Web Browser > Unknown
                if (IsMobileApp(request))
                {
                    _logger.LogDebug("Detected Mobile App client");
                    return ClientType.MobileApp;
                }

                if (IsApiClient(request))
                {
                    _logger.LogDebug("Detected API Client");
                    return ClientType.ApiClient;
                }

                if (IsWebClient(request))
                {
                    _logger.LogDebug("Detected Web Browser client");
                    return ClientType.WebBrowser;
                }

                _logger.LogDebug("Client type unknown");
                return ClientType.Unknown;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error detecting client type");
                return ClientType.Unknown;
            }
        }

        public bool IsWebClient(HttpRequest request)
        {
            var userAgent = request.Headers["User-Agent"].ToString().ToLower();
            var acceptHeader = request.Headers["Accept"].ToString().ToLower();
            var contentType = request.ContentType?.ToLower();

            // Check for browser user agents
            var browserIndicators = new[]
            {
                "mozilla", "chrome", "safari", "firefox", "edge", "opera", "msie", "trident"
            };

            var isBrowser = browserIndicators.Any(indicator => userAgent.Contains(indicator));

            // Check for HTML acceptance (browsers typically accept HTML)
            var acceptsHtml = acceptHeader.Contains("text/html") || acceptHeader.Contains("*/*");

            // Check if it's a form submission (web forms)
            var isFormSubmission = contentType?.Contains("application/x-www-form-urlencoded") == true ||
                                 contentType?.Contains("multipart/form-data") == true;

            // Check for AJAX requests (still web clients)
            var isAjax = request.Headers["X-Requested-With"].ToString().ToLower() == "xmlhttprequest";

            // Check for ASP.NET MVC specific headers
            var isMvcRequest = request.Headers.ContainsKey("X-Requested-With") ||
                             request.Headers.ContainsKey("X-Requested-By");

            return isBrowser && (acceptsHtml || isFormSubmission || isAjax || isMvcRequest);
        }

        public bool IsMobileApp(HttpRequest request)
        {
            var userAgent = request.Headers["User-Agent"].ToString().ToLower();
            var acceptHeader = request.Headers["Accept"].ToString().ToLower();
            var contentType = request.ContentType?.ToLower();

            // Check for mobile app user agents
            var mobileAppIndicators = new[]
            {
                "wtgmobileapp", "wmvcs-mobile", "xamarin", "maui", "android", "ios", "mobile-app"
            };

            var isMobileApp = mobileAppIndicators.Any(indicator => userAgent.Contains(indicator));

            // Check for JSON-only acceptance (mobile apps typically only accept JSON)
            var acceptsOnlyJson = acceptHeader.Contains("application/json") && 
                                !acceptHeader.Contains("text/html") && 
                                !acceptHeader.Contains("*/*");

            // Check for custom headers that mobile apps might send
            var hasCustomHeaders = request.Headers.ContainsKey("X-Mobile-App") ||
                                 request.Headers.ContainsKey("X-Client-Type") ||
                                 request.Headers.ContainsKey("X-App-Version") ||
                                 request.Headers.ContainsKey("X-Platform");

            // Check for mobile-specific content types
            var isJsonRequest = contentType?.Contains("application/json") == true;

            return isMobileApp || (acceptsOnlyJson && hasCustomHeaders) || (isJsonRequest && hasCustomHeaders);
        }

        public bool IsApiClient(HttpRequest request)
        {
            var acceptHeader = request.Headers["Accept"].ToString().ToLower();
            var contentType = request.ContentType?.ToLower();
            var userAgent = request.Headers["User-Agent"].ToString().ToLower();

            // Check for API client indicators
            var apiIndicators = new[]
            {
                "postman", "insomnia", "curl", "httpie", "rest-client", "api-client", "swagger"
            };

            var isApiTool = apiIndicators.Any(indicator => userAgent.Contains(indicator));

            // Check for JSON-only acceptance
            var acceptsOnlyJson = acceptHeader.Contains("application/json") && 
                                !acceptHeader.Contains("text/html") && 
                                !acceptHeader.Contains("*/*");

            // Check for API-specific content types
            var isJsonRequest = contentType?.Contains("application/json") == true;

            // Check for API documentation access
            var isApiDocRequest = request.Path.StartsWithSegments("/api-docs") ||
                                request.Path.StartsWithSegments("/swagger");

            return isApiTool || (acceptsOnlyJson && isJsonRequest) || isApiDocRequest;
        }
    }
}
