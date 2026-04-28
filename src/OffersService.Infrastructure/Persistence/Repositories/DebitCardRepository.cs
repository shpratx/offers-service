using OffersService.Domain.Entities;
using OffersService.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace OffersService.Infrastructure.Persistence.Repositories;

public class DebitCardRepository(OffersDbContext db) : IDebitCardRepository
{
    public async Task<DebitCard?> GetByApplicationIdAsync(Guid applicationId, CancellationToken ct = default) =>
        await db.DebitCards.FirstOrDefaultAsync(d => d.ApplicationId == applicationId, ct);

    public async Task AddAsync(DebitCard card, CancellationToken ct = default)
    {
        await db.DebitCards.AddAsync(card, ct);
        await db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(DebitCard card, CancellationToken ct = default)
    {
        card.UpdatedAt = DateTime.UtcNow;
        db.DebitCards.Update(card);
        await db.SaveChangesAsync(ct);
    }
}
