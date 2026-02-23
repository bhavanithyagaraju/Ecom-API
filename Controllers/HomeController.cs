using Microsoft.AspNetCore.Mvc;

namespace ECom_API.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
