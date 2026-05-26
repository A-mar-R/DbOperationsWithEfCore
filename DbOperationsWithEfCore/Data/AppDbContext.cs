using Microsoft.EntityFrameworkCore;
namespace DbOperationsWithEfCore.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
            
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<CurrencyType>().HasData(
                new CurrencyType() { Id = 1, Title = "INR" ,Description = "Indian Rupee" },
                new CurrencyType() { Id = 2, Title = "INR" ,Description = "Indian Rupee" },             
                new CurrencyType() { Id = 3, Title = "INR" ,Description = "Indian Rupee" },
                new CurrencyType() { Id = 4, Title = "INR" ,Description = "Indian Rupee" });

            modelBuilder.Entity<language>().HasData(
                new language() { Id = 1, Title = "English" ,Description = "English Language" },
                new language() { Id = 2, Title = "Spanish" ,Description = "Spanish Language" },             
                new language() { Id = 3, Title = "French" ,Description = "French Language" },
                new language() { Id = 4, Title = "German" ,Description = "German Language " });
        }
        public DbSet<Book> Books { get; set; }
        public DbSet<language> Languages { get; set; }
        public DbSet<BookPrice> BookPrices { get; set; }
        public DbSet<CurrencyType> CurrencyTypes { get; set; }
    }
}
