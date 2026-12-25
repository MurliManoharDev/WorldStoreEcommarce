using Microsoft.EntityFrameworkCore;
using WorldStore.DataAccess.Models;

namespace WorldStore.DataAccess
{
    public class WorldStoreDBcontext : DbContext
    {
        public WorldStoreDBcontext(DbContextOptions<WorldStoreDBcontext> options)
            : base(options)
        {
        }

        public DbSet<Customer> Customers { get; set; }
    }

}
