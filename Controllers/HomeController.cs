using Microsoft.AspNetCore.Mvc;
using CVPortfolio.Models;

namespace CVPortfolio.Controllers
{
    public class HomeController : Controller
    {
        // In a real app you'd inject a service/repository.
        // Here we keep it simple: the model is self-contained.
        private ProfileViewModel GetProfile() => new ProfileViewModel();

        // GET /
        public IActionResult Index()
        {
            var profile = GetProfile();
            return View(profile);
        }

        // GET /Home/About
        public IActionResult About()
        {
            var profile = GetProfile();
            return View(profile);
        }

        // GET /Home/Projects
        public IActionResult Projects()
        {
            var profile = GetProfile();
            return View(profile);
        }

        // GET /Home/Contact
        public IActionResult Contact()
        {
            var profile = GetProfile();
            return View(profile);
        }

        // POST /Home/Contact  – handles the contact form submission
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Contact(string name, string email, string message)
        {
            if (string.IsNullOrWhiteSpace(name) || string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(message))
            {
                TempData["Error"] = "All fields are required.";
                return RedirectToAction(nameof(Contact));
            }

            // In production: send an email, write to DB, etc.
            TempData["Success"] = $"Thanks {name}! Your message has been received.";
            return RedirectToAction(nameof(Contact));
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View();
        }
    }
}