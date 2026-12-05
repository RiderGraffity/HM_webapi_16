using HM_webapi_7.Model;
using Microsoft.EntityFrameworkCore; 

namespace HM_webapi_7
{
    public class ProductsDbContext : DbContext
    {
        public  DbSet<ProductEntity> Products { get; set; }
        public DbSet<ProductImageEntity> ProductImages { get; set; }
        public DbSet<UserEntity> Users { get; set; }


        public ProductsDbContext(DbContextOptions<ProductsDbContext> options)
            : base(options)
        {
        }

    }
}
