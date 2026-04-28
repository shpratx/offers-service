using OffersService.Domain.Entities;
using OffersService.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace OffersService.Infrastructure.Persistence.Repositories;

public class DisbursementRepository(OffersDbContext db) : IDisbursementRepository
{
    public async Task<Disbursement?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await db.Disbursements.FirstOrDefaultAsync(d => d.Id == id, ct);

    public async Task<Disbursement?> GetByApplicationIdAsync(Guid applicationId, CancellationToken ct = default) =>
        await db.Disbursements.FirstOrDefaultAsync(d => d.ApplicationId == applicationId, ct);

    public async Task AddAsync(Disbursement disbursement, CancellationToken ct = default)
    {
        await db.Disbursements.AddAsync(disbursement, ct);
        await db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Disbursement disbursement, CancellationToken ct = default)
    {
        disbursement.UpdatedAt = DateTime.UtcNow;
        db.Disbursements.Update(disbursement);
        await db.SaveChangesAsync(ct);
    }
}
