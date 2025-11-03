using Microsoft.AspNetCore.Mvc;
using WMVCS_ST10484249.Models.DTOs;

namespace WMVCS_ST10484249.Services
{
    /// <summary>
    /// Service for handling different response types based on client type
    /// </summary>
    public interface IResponseService
    {
        Task<IActionResult> CreateLoginResponse(ClientType clientType, LoginResponse loginResponse, string? returnUrl = null);
        IActionResult CreateErrorResponse(ClientType clientType, string message, int statusCode = 400);
        IActionResult CreateSuccessResponse(ClientType clientType, object data, string? redirectUrl = null);
    }
}
