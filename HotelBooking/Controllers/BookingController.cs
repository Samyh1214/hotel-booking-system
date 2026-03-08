using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers
{
    public class BookingController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
