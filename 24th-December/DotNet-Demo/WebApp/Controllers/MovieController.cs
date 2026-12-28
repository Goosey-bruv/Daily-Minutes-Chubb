using Microsoft.AspNetCore.Mvc;

namespace WebApp.Controllers
{
    public class MovieController : Controller
    {
        public IActionResult Index()
        {
            ViewData["MovieName"] = "Interstellar";
            ViewData["Director"] = "Christopher Nolan";
            ViewData["Genre"] = "Science Fiction";
            ViewData["Duration"] = "169 minutes";
            ViewData["ReleaseYear"] = 2014;

            return View();
        }

        public IActionResult Recommendations()
        {
            ViewBag.Movies = new List<string>
            {
                "Arrival",
                "Blade Runner 2049",
                "Dune: Part Two",
                "Inception",
                "The Martian"
            };

            // Retrieve a ViewData value via ViewBag (note: ViewData does not persist across separate requests)
            ViewBag.FeaturedFromViewData = ViewData["MovieName"] ?? "Interstellar (set on Index)";

            return View();
        }
    }
}
