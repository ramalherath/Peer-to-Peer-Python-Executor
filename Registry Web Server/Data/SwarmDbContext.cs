using SharedDtos;

namespace Registry_Web_Server.Data
{
    using Microsoft.EntityFrameworkCore;
    using Registry_Web_Server.Models;

    public class SwarmDbContext : DbContext
    {
        public DbSet<ClientInfo> Clients { get; set; }
        public DbSet<JobResult> JobResults { get; set; }
        public SwarmDbContext(DbContextOptions<SwarmDbContext> opts) : base(opts) { }
    }

}
