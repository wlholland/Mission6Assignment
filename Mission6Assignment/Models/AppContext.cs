using Microsoft.EntityFrameworkCore;

namespace Mission6Assignment.Models
{
    public class DefaultApplicationContext : DbContext
    {
        public DefaultApplicationContext(DbContextOptions<DefaultApplicationContext> options) : base(options)
        {
        }

        public DbSet<Application> Applications { get; set; }
    }
}
