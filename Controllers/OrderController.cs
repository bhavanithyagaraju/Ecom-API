using Microsoft.AspNetCore.Mvc;

namespace ECom_API.Controllers
{
    public class OrderController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
