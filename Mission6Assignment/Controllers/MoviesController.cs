using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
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
            // populate categories for the dropdown in Enter view
            ViewBag.Categories = _context.Categories.ToList();
            return View();
        }

        // GET: /Movies/Edit/5
        public IActionResult Edit(int id)
        {
            var movie = _context.Movies.Find(id);
            if (movie == null)
            {
                return NotFound();
            }
            ViewBag.Categories = _context.Categories.ToList();
            return View("Enter", movie);
        }

        // GET: /Movies/List
        public IActionResult List()
        {
            // Include Category navigation so view can display CategoryName
            var movies = _context.Movies
                .Include(m => m.Category)
                .OrderBy(m => m.Title)
                .ToList();
            return View(movies);
        }

        // POST: /Movies/Enter
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Enter(Movie movie)
        {
            if (ModelState.IsValid)
            {
                if (movie.MovieId == 0)
                {
                    _context.Add(movie);
                }
                else
                {
                    // load the existing entity and apply changes to avoid tracking/Update issues
                    var existing = _context.Movies.Find(movie.MovieId);
                    if (existing == null) return NotFound();

                    existing.CategoryId = movie.CategoryId;
                    existing.Title = movie.Title;
                    existing.Year = movie.Year;
                    existing.Director = movie.Director;
                    existing.Rating = movie.Rating;
                    existing.Edited = movie.Edited;
                    existing.LentTo = movie.LentTo;
                    existing.CopiedToPlex = movie.CopiedToPlex;
                    existing.Notes = movie.Notes;
                }

                _context.SaveChanges();
                return RedirectToAction("List");
            }

            // repopulate categories if validation fails
            ViewBag.Categories = _context.Categories.ToList();
            return View(movie);
        }

        // POST: /Movies/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var movie = _context.Movies.Find(id);
            if (movie == null) return NotFound();
            _context.Movies.Remove(movie);
            _context.SaveChanges();
            return RedirectToAction("List");
        }
    }
}
