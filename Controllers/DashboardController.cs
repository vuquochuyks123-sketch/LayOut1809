using Microsoft.AspNetCore.Mvc;

namespace AdminDemo.Controllers
{
    public class DashboardController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
