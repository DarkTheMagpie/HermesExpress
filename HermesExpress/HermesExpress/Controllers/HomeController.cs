
using Microsoft.AspNetCore.Mvc;

namespace HermesExpress.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
