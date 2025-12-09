using Microsoft.EntityFrameworkCore;
using ZkviApp.Models;

namespace ZkviApp.Data
{
    public class ZkviAppContext : DbContext
    {
        public ZkviAppContext(DbContextOptions<ZkviAppContext> options)
            : base(options) {}

        public DbSet<Team> Teams { get; set; }

    }
}
