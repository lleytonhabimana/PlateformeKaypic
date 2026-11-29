using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PlateformeKaypic.Data;
using PlateformeKaypic.Models;
using Stripe.Checkout;

namespace PlateformeKaypic.Controllers
{
    [Authorize]
    public class PayementController : Controller
    {
        private readonly KaypicDbContext _context;
        private readonly UserManager<Users> _userManager;

        public PayementController(
            KaypicDbContext context,
            UserManager<Users> userManager)
        {
            _context = context;
            _userManager = userManager;
        }

        public IActionResult Index()
        {
            var memberships = _context.Memberships.ToList();
            return View(memberships);
        }

        [HttpPost]
        public IActionResult Checkout(MembershipEntity item)
        {
            if (item == null)
            {
                TempData["Erreur"] = "Sélection invalide !";
                return RedirectToAction("Index");
            }

            // 🔐 Sauvegarde temporaire
            HttpContext.Session.SetString("MembershipName", item.Membership);
            HttpContext.Session.SetString("MembershipImage", item.ImagePath);

            var domain = "https://localhost:44345/";

            var options = new SessionCreateOptions
            {
                SuccessUrl = domain + "Payement/OrderConfirmation",
                CancelUrl = domain + "Payement/Cancel",
                Mode = "payment",
                LineItems = new List<SessionLineItemOptions>
                {
                    new SessionLineItemOptions
                    {
                        PriceData = new SessionLineItemPriceDataOptions
                        {
                            UnitAmount = (long)(item.Rate * 100),
                            Currency = "cad",
                            ProductData = new SessionLineItemPriceDataProductDataOptions
                            {
                                Name = item.Membership
                            }
                        },
                        Quantity = 1
                    }
                }
            };

            var service = new SessionService();
            var session = service.Create(options);

            TempData["SessionId"] = session.Id;
            Response.Headers.Add("Location", session.Url);

            return new StatusCodeResult(303);
        }

        [Authorize]
        public async Task<IActionResult> OrderConfirmation()
        {
            var sessionId = TempData["SessionId"]?.ToString();
            if (sessionId == null)
                return RedirectToAction("Index");

            var service = new SessionService();
            var stripeSession = service.Get(sessionId);

            if (stripeSession.PaymentStatus != "paid")
                return View("Cancel");

            var user = await _userManager.GetUserAsync(User);
            if (user == null)
                return RedirectToAction("Index");

            var membershipName = HttpContext.Session.GetString("MembershipName");

            var membership = await _context.Memberships
                .FirstOrDefaultAsync(m => m.Membership == membershipName);

            if (membership != null)
            {
                user.MembershipId = membership.Id;
                await _userManager.UpdateAsync(user);
            }

            return View("Success");
        }

        public IActionResult Success() => View();
        public IActionResult Cancel() => View();
    }
}
