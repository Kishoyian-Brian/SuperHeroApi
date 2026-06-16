using Microsoft.EntityFrameworkCore;
using MyControllerApi.Entities;

namespace MyControllerApi.Data
{
    public class DataContext : DbContext
    {
        public DataContext(DbContextOptions<DataContext> options)
            : base(options)
        {
        }

        public DbSet<SuperHeroEntity> SuperHeroes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<SuperHeroEntity>().ToTable("SuperHeroes");
        }
    }
}