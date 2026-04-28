using OffersService.Application.DTOs;
using OffersService.Domain.Entities;
using OffersService.Domain.Interfaces;
using MediatR;

namespace OffersService.Application.Commands;

public record AcceptOfferCommand(
    Guid ApplicationId,
    string SignatureType,
    string SignatureData) : IRequest<ContractDto>;

public class AcceptOfferCommandHandler(
    IOfferRepository offerRepository,
    IContractRepository contractRepository) : IRequestHandler<AcceptOfferCommand, ContractDto>
{
    public async Task<ContractDto> Handle(AcceptOfferCommand request, CancellationToken ct)
    {
        var offer = await offerRepository.GetByApplicationIdAsync(request.ApplicationId, ct)
            ?? throw new InvalidOperationException("No offer found for this application.");

        if (offer.Status != "Generated")
            throw new InvalidOperationException("Offer is not in a valid state for acceptance.");

        if (offer.ValidUntil < DateTime.UtcNow)
            throw new InvalidOperationException("Offer has expired.");

        offer.Status = "Accepted";
        offer.UpdatedAt = DateTime.UtcNow;
        await offerRepository.UpdateAsync(offer, ct);

        var contract = new Contract
        {
            ApplicationId = request.ApplicationId,
            OfferId = offer.Id,
            SignatureType = request.SignatureType,
            SignatureData = request.SignatureData,
            SignedAt = DateTime.UtcNow,
            CoolingPeriodEndsAt = DateTime.UtcNow.AddHours(24)
        };

        await contractRepository.AddAsync(contract, ct);

        return new ContractDto(
            contract.Id, contract.ApplicationId, contract.OfferId,
            contract.ContractType, contract.SignatureType, contract.SignedAt,
            contract.CoolingPeriodEndsAt, contract.Status);
    }
}
