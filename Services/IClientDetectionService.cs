using Microsoft.AspNetCore.Http;

namespace WMVCS_ST10484249.Services
{
    public interface IClientDetectionService
    {
        ClientType DetectClientType(HttpRequest request);
        bool IsWebClient(HttpRequest request);
        bool IsMobileApp(HttpRequest request);
        bool IsApiClient(HttpRequest request);
    }

    public enum ClientType
    {
        WebBrowser,
        MobileApp,
        ApiClient,
        Unknown
    }
}
