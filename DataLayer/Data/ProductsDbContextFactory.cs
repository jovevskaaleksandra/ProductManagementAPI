using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace DataLayer.Data
{
    public class ProductsDbContextFactory : IDesignTimeDbContextFactory<ProductsDbContext>
    {
        public ProductsDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<ProductsDbContext>();
            optionsBuilder.UseSqlServer("Server=DESKTOP-0QLDBTI\\SQLEXPRESS;Database=ProductInventoryDb; Trusted_Connection=True; TrustServerCertificate=True;",
                b => b.MigrationsAssembly("DataLayer"));
  
            return new ProductsDbContext(optionsBuilder.Options);
        }
    }
}
