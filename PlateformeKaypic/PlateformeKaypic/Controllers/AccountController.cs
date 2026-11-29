/*using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;

namespace PlateformeKaypic.Controllers
{
    public class AccountController : Controller
    {
        // GET: /Account/Login
        public IActionResult Login(string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View();
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Login(string username, string password, string? returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;

            // Auth pour l’instant (à remplacer plus tard par Identity)
            if (username == "root" && password == "root")
            {
                HttpContext.Session.SetString("UserName", username);

                if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                {
                    return Redirect(returnUrl);
                }

                return RedirectToAction("Index", "Home");
            }

            ViewBag.ErrorMessage = "Identifiants incorrects !";
            return View();
        }

        // Déconnexion
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Login");
        }
    }
}
*/