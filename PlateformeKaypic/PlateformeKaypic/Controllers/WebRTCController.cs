using Microsoft.AspNetCore.Mvc;

namespace PlateformeKaypic.Controllers
{
    public class WebRTCController : Controller
    {
        public IActionResult Index()
        {
            return View("WebRTC");
        }
        public IActionResult WebRTC()
        {
            return View();
        }
    }
}
