using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers
{
    public class ReservationController : Controller
    {
        public IActionResult Book()
        {
            TempData["ConfirmationMessage"] = "Your room reservation is confirmed.";
            ViewData["HotelName"] = "Grand Horizon Hotel";
            ViewBag.RoomType = "Deluxe King";

            // ViewData and ViewBag are cleared on RedirectToAction; TempData survives one redirect
            return RedirectToAction(nameof(Confirmation));
        }

        public IActionResult Confirmation()
        {
            // Peek reads TempData without marking it for deletion; Keep retains it for another request
            ViewBag.PeekedMessage = TempData.Peek("ConfirmationMessage");
            TempData.Keep("ConfirmationMessage");

            return View();
        }
    }
}
