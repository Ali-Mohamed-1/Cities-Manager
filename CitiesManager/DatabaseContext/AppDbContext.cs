using CitiesManager.Models;
using Microsoft.EntityFrameworkCore;

namespace CitiesManager.DatabaseContext
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }
        public AppDbContext() { }

        public DbSet<City> Cities { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<City>().HasData(
                new City { Id = Guid.Parse("2B96CFB0-3B7B-4FCB-BBC6-012B0A386849") , Name = "New York" },
                new City { Id = Guid.Parse("EA12E7FE-F87E-496C-98F9-8F9D572794EE") , Name = "Los Angeles" },
                new City { Id = Guid.Parse("79A0EC59-26E7-4EFC-8B3C-06A32966E709") , Name = "Chicago" }
            );
        }
    }
}
