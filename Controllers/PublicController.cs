using Microsoft.AspNetCore.Mvc;

namespace WMVCS_ST10484249.Controllers
{
    public class PublicController : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            return Json(new { 
                message = "WMVCS Public Access - Application is running!",
                timestamp = DateTime.UtcNow,
                status = "OK",
                urls = new {
                    home = "/",
                    login = "/Auth/Login",
                    register = "/Auth/Register",
                    test = "/Test",
                    demo = "/Demo/AdminDashboard",
                    swagger = "/swagger"
                }
            });
        }

        [HttpGet]
        public IActionResult Status()
        {
            return Json(new {
                application = "WMVCS - Watershed Management System",
                status = "Running",
                authentication = "Available",
                database = "Connected",
                timestamp = DateTime.UtcNow
            });
        }
    }
}

