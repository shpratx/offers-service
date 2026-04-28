using OffersService.Domain.Entities;

namespace OffersService.Domain.Interfaces;

public interface IDisbursementRepository
{
    Task<Disbursement?> GetByIdAsync(Guid id, CancellationToken ct = default);
    Task<Disbursement?> GetByApplicationIdAsync(Guid applicationId, CancellationToken ct = default);
    Task AddAsync(Disbursement disbursement, CancellationToken ct = default);
    Task UpdateAsync(Disbursement disbursement, CancellationToken ct = default);
}
