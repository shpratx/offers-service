using OffersService.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace OffersService.Infrastructure.Persistence;

public class OffersDbContext(DbContextOptions<OffersDbContext> options) : DbContext(options)
{
    public DbSet<Offer> Offers => Set<Offer>();
    public DbSet<Contract> Contracts => Set<Contract>();
    public DbSet<DebitCard> DebitCards => Set<DebitCard>();
    public DbSet<Disbursement> Disbursements => Set<Disbursement>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(OffersDbContext).Assembly);
    }
}
