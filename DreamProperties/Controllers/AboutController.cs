using Microsoft.AspNetCore.Mvc;

namespace DreamProperties.Controllers
{
    public class AboutController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
