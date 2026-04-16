using Microsoft.EntityFrameworkCore;

namespace VFS.Agent.Infrastructure.Persistence.Entities
{
    public partial class AgentDbContext : DbContext
    {
        public AgentDbContext()
        {
        }

        public AgentDbContext(DbContextOptions<AgentDbContext> options)
            : base(options)
        {
        }

        public virtual DbSet<VfsAgentRegistration> VfsAgentRegistrations { get; set; }
    }
}
