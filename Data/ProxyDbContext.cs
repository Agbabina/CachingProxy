
using CachingProxy.Models;
using Microsoft.EntityFrameworkCore;

namespace CachingProxy.Data
{
    public class ProxyDbContext : DbContext
    {
        public ProxyDbContext(
            DbContextOptions<ProxyDbContext> options)
            : base(options)
        {
        }

        public DbSet<ProxyRequestLog> RequestLogs { get; set; }
    }
}
