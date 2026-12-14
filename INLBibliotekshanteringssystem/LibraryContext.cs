using Microsoft.EntityFrameworkCore;

namespace INLBibliotekshanteringssystem
{
    public class LibraryContext : DbContext
    {
        public DbSet<Account> Accounts => Set<Account>();
        public DbSet<Book> Books => Set<Book>();
        

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
            @"Server=(localdb)\MSSQLLocalDB; 
            Database=Library; 
            Trusted_Connection=True; 
            TrustServerCertificate=True");
        }
    }
}
