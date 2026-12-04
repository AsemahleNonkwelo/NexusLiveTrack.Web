using Microsoft.EntityFrameworkCore;
using NexusLiveTrack.Web.Models;

namespace NexusLiveTrack.Web.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        // Database tables
        public DbSet<Product> Products { get; set; }
    }
}