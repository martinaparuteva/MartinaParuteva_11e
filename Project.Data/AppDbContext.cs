using Microsoft.EntityFrameworkCore;
using Project.Data.Models;

namespace Project.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext() { }

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Recipe> Recipes { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                // Задаване на Connection String към локалния SQL Server Express / LocalDB
                string connectionString = @"Server=(localdb)\MSSQLLocalDB;Database=RecipeManagementDb;Trusted_Connection=True;Integrated Security=True;";
                optionsBuilder.UseSqlServer(connectionString);
            }
        }
    }
}