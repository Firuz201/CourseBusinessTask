using Microsoft.AspNetCore.Mvc;

namespace BusinessProj.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
