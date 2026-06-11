using Microsoft.AspNetCore.Mvc;

namespace JobPortalDev.Controllers
{
    public class ApplicationsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
