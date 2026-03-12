using Microsoft.EntityFrameworkCore;
using Sentinel.Models;
using System.Reflection.Emit;

namespace Sentinel.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        // This creates the "Incidents" table in SQL Server
        public DbSet<IncidentReport> Incidents { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Professional touch: Ensure enums are stored as strings in the DB 
            // This makes the database readable for external analytics tools.
            modelBuilder.Entity<IncidentReport>()
                .Property(i => i.Status)
                .HasConversion<string>();

            modelBuilder.Entity<IncidentReport>()
                .Property(i => i.Severity)
                .HasConversion<string>();
        }
    }
}