using OffersService.Domain.Entities;

namespace OffersService.Domain.Interfaces;

public interface IOfferRepository
{
    Task<Offer?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Offer?> GetByApplicationIdAsync(Guid applicationId, CancellationToken ct = default);
    Task AddAsync(Offer offer, CancellationToken ct = default);
    Task UpdateAsync(Offer offer, CancellationToken ct = default);
}
