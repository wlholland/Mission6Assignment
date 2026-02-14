using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Mission6Assignment.Models;

namespace Mission6Assignment.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult GetToKnowJoel ()
        {
            return View();
        }

        // Navigate to the movie entry form
        public IActionResult EnterMovie()
        {
            return RedirectToAction("Enter", "Movies");
        }
    }
}
