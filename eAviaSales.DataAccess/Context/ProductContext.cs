using eAviaSales.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace eAviaSales.DataAccess.Context
{
    public class ProductContext : DbContext
    {
        public DbSet<ProductData> Products { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            options.UseSqlite(DbSession.ConnectionString);
        }
    }
}
