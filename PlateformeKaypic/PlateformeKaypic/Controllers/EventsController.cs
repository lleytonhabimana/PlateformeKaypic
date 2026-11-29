using Microsoft.AspNetCore.Mvc;

namespace PlateformeKaypic.Controllers
{
    public class EventsController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
