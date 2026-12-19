using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MiniSupermarket.API.Data
{
    public class SupermarketDbContextFactory : IDesignTimeDbContextFactory<SupermarketDbContext>
    {
        public SupermarketDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<SupermarketDbContext>();
            optionsBuilder.UseSqlServer("Server=localhost;Database=HanaShopDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true");
            return new SupermarketDbContext(optionsBuilder.Options);
        }
    }
}
