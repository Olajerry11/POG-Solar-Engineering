using Microsoft.EntityFrameworkCore;

namespace POG_Solar_ERP.Models
{
    // The DbContext is the bridge to the database
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // This tells the database to create a table specifically for your Appliances
        public DbSet<Appliance> Appliances { get; set; }
    }
}