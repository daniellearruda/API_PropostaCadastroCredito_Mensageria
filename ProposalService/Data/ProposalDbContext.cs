using Microsoft.EntityFrameworkCore;

namespace ProposalService.Data;

public class ProposalDbContext : DbContext
{
    public ProposalDbContext(DbContextOptions<ProposalDbContext> options) : base(options) { }

    public DbSet<Proposal> Proposals => Set<Proposal>();
}
