
using Microsoft.EntityFrameworkCore;
using ShopsphereWeb.Models;

namespace ShopsphereWeb.Models
{
    public class ShopWebDbContext : DbContext
    {
        public ShopWebDbContext(DbContextOptions<ShopWebDbContext> options) : base(options)
        {

        }
        public DbSet<DataModel> Customer { get; set; }
    }
}
