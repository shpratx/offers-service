using OffersService.Domain.Entities;
using OffersService.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace OffersService.Infrastructure.Persistence.Repositories;

public class OfferRepository(OffersDbContext db) : IOfferRepository
{
    public async Task<Offer?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await db.Offers.FirstOrDefaultAsync(o => o.Id == id, ct);

    public async Task<Offer?> GetByApplicationIdAsync(Guid applicationId, CancellationToken ct = default) =>
        await db.Offers.FirstOrDefaultAsync(o => o.ApplicationId == applicationId, ct);

    public async Task AddAsync(Offer offer, CancellationToken ct = default)
    {
        await db.Offers.AddAsync(offer, ct);
        await db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Offer offer, CancellationToken ct = default)
    {
        offer.UpdatedAt = DateTime.UtcNow;
        db.Offers.Update(offer);
        await db.SaveChangesAsync(ct);
    }
}
