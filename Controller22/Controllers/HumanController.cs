using Microsoft.AspNetCore.Mvc;

namespace Controller22.Controllers
{
    public class HumanController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
        public IActionResult Info()
        {
            return View();
        }
    }
}
