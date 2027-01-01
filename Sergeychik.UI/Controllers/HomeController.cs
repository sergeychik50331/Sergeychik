using Microsoft.AspNetCore.Mvc;

namespace Sergeychik.UI.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
