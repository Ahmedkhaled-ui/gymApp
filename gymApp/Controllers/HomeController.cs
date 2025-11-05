using gymmanagementBLL.Servecies.interfaces;
using Microsoft.AspNetCore.Mvc;

namespace gymApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly IAnaliytics analiytics;

        public HomeController(IAnaliytics analiytics)
        {
            this.analiytics = analiytics;
        }

        public IActionResult Index()
        {
            return View(analiytics.GetAnaliyticsData());
        }
    }
}
