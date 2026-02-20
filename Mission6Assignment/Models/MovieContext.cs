using Microsoft.EntityFrameworkCore;

namespace Mission6Assignment.Models
{
    // Consolidated DbContext for the application. This context stores Movie entities.
    public class MovieContext : DbContext
    {
        public MovieContext(DbContextOptions<MovieContext> options) : base(options)
        {
        }

        // Movies DbSet stores the Movie entities in the SQLite database.
        public DbSet<Movie> Movies { get; set; }

        // Categories DbSet maps the Categories table in the DB
        public DbSet<Category> Categories { get; set; }
    }
}
