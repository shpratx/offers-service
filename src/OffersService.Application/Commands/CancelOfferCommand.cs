using OffersService.Application.DTOs;
using OffersService.Domain.Interfaces;
using MediatR;

namespace OffersService.Application.Commands;

public record CancelOfferCommand(Guid ApplicationId) : IRequest<ContractDto>;

public class CancelOfferCommandHandler(
    IOfferRepository offerRepository,
    IContractRepository contractRepository) : IRequestHandler<CancelOfferCommand, ContractDto>
{
    public async Task<ContractDto> Handle(CancelOfferCommand request, CancellationToken ct)
    {
        var contract = await contractRepository.GetByApplicationIdAsync(request.ApplicationId, ct)
            ?? throw new InvalidOperationException("No contract found for this application.");

        if (contract.CoolingPeriodEndsAt <= DateTime.UtcNow)
            throw new InvalidOperationException("Cooling-off period has expired. Cancellation is not allowed.");

        var offer = await offerRepository.GetByApplicationIdAsync(request.ApplicationId, ct)
            ?? throw new InvalidOperationException("No offer found for this application.");

        offer.Status = "Voided";
        offer.UpdatedAt = DateTime.UtcNow;
        await offerRepository.UpdateAsync(offer, ct);

        contract.Status = "Cancelled";
        contract.UpdatedAt = DateTime.UtcNow;
        await contractRepository.UpdateAsync(contract, ct);

        return new ContractDto(
            contract.Id, contract.ApplicationId, contract.OfferId,
            contract.ContractType, contract.SignatureType, contract.SignedAt,
            contract.CoolingPeriodEndsAt, contract.Status);
    }
}
