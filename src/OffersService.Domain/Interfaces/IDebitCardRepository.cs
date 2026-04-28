using OffersService.Domain.Entities;

namespace OffersService.Domain.Interfaces;

public interface IDebitCardRepository
{
    Task<DebitCard?> GetByApplicationIdAsync(Guid applicationId, CancellationToken ct = default);
    Task AddAsync(DebitCard card, CancellationToken ct = default);
    Task UpdateAsync(DebitCard card, CancellationToken ct = default);
}
