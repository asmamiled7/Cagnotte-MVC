
using Microsoft.AspNetCore.Mvc;

namespace Cagnotte.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
