using Microsoft.AspNetCore.Mvc;
using Mission6Assignment.Models;

namespace Mission6Assignment.Controllers
{
    public class MoviesController : Controller
    {
        private readonly MovieContext _context;

        public MoviesController(MovieContext context)
        {
            _context = context;
        }

        // GET: /Movies/Enter
        public IActionResult Enter()
        {
            return View();
        }

        // GET: /Movies/List
        public IActionResult List()
        {
            var movies = _context.Movies.ToList();
            return View(movies);
        }

        // POST: /Movies/Enter
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Enter(Movie movie)
        {
            if (ModelState.IsValid)
            {
                _context.Add(movie);
                _context.SaveChanges();
                return RedirectToAction("List");
            }

            return View(movie);
        }
    }
}
