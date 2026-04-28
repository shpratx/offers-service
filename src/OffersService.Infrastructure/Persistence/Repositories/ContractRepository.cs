using OffersService.Domain.Entities;
using OffersService.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace OffersService.Infrastructure.Persistence.Repositories;

public class ContractRepository(OffersDbContext db) : IContractRepository
{
    public async Task<Contract?> GetByIdAsync(Guid id, CancellationToken ct = default) =>
        await db.Contracts.FirstOrDefaultAsync(c => c.Id == id, ct);

    public async Task<Contract?> GetByApplicationIdAsync(Guid applicationId, CancellationToken ct = default) =>
        await db.Contracts.FirstOrDefaultAsync(c => c.ApplicationId == applicationId, ct);

    public async Task AddAsync(Contract contract, CancellationToken ct = default)
    {
        await db.Contracts.AddAsync(contract, ct);
        await db.SaveChangesAsync(ct);
    }

    public async Task UpdateAsync(Contract contract, CancellationToken ct = default)
    {
        contract.UpdatedAt = DateTime.UtcNow;
        db.Contracts.Update(contract);
        await db.SaveChangesAsync(ct);
    }
}
