using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using Mission6Assignment.Models;
using System.Linq;

namespace Mission6Assignment.Controllers
{
    public class MoviesController : Controller
    {
        private readonly MovieContext _context;
        private readonly ILogger<MoviesController> _logger;

        public MoviesController(MovieContext context, ILogger<MoviesController> logger)
        {
            _context = context;
            _logger = logger;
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
        public IActionResult List(string? q)
        {
            // remember search term for the view
            ViewBag.SearchTerm = q;

            // Include Category navigation so view can display CategoryName
            var moviesQuery = _context.Movies
                .Include(m => m.Category)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(q))
            {
                // simple server-side filter across a few fields
                moviesQuery = moviesQuery.Where(m => m.Title.Contains(q)
                    || (m.Director != null && m.Director.Contains(q))
                    || (m.Rating != null && m.Rating.Contains(q))
                    || (m.Category != null && m.Category.CategoryName.Contains(q)));
            }

            var movies = moviesQuery
                .OrderBy(m => m.Title)
                .ToList();

            return View(movies);
        }

        // POST: /Movies/Enter
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Enter(Movie movie)
        {
            // log submitted form values to help diagnose why new movies are not being saved
            try
            {
                var formPairs = Request.Form.Select(kvp => kvp.Key + "=" + string.Join(",", kvp.Value));
                _logger.LogInformation("Enter POST form: {Form}", string.Join(";", formPairs));
            }
            catch { }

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

                try
                {
                    _context.SaveChanges();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error saving movie (id={MovieId})", movie.MovieId);
                    ModelState.AddModelError("", "An error occurred saving the movie.");
                    ViewBag.Categories = _context.Categories.ToList();
                    return View(movie);
                }

                return RedirectToAction("List");
            }

            // log modelstate errors to help debugging
            _logger.LogWarning("Invalid model state when saving movie: {@Model}", new {
                movie.MovieId,
                movie.CategoryId,
                movie.Title,
                movie.Year,
                movie.Director,
                movie.Rating,
                movie.Edited,
                movie.LentTo,
                movie.CopiedToPlex,
                movie.Notes
            });

            foreach (var kv in ModelState)
            {
                if (kv.Value.Errors.Count > 0)
                {
                    foreach (var err in kv.Value.Errors)
                    {
                        _logger.LogWarning("ModelState error for {Key}: {Error}", kv.Key, err.ErrorMessage);
                    }
                }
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
