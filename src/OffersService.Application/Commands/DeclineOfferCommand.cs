using OffersService.Application.DTOs;
using OffersService.Domain.Interfaces;
using MediatR;

namespace OffersService.Application.Commands;

public record DeclineOfferCommand(Guid ApplicationId) : IRequest<OfferDto>;

public class DeclineOfferCommandHandler(
    IOfferRepository offerRepository) : IRequestHandler<DeclineOfferCommand, OfferDto>
{
    public async Task<OfferDto> Handle(DeclineOfferCommand request, CancellationToken ct)
    {
        var offer = await offerRepository.GetByApplicationIdAsync(request.ApplicationId, ct)
            ?? throw new InvalidOperationException("No offer found for this application.");

        offer.Status = "Voided";
        offer.UpdatedAt = DateTime.UtcNow;
        await offerRepository.UpdateAsync(offer, ct);

        return new OfferDto(
            offer.Id, offer.ApplicationId, offer.Amount, offer.Tenure,
            offer.ProfitRatePercent, offer.AdminFeePercent, offer.AdminFeeAmount,
            offer.VatAmount, offer.MonthlyPayment, offer.TotalRepayment,
            offer.NetDisbursement, offer.TotalCostOfCredit, offer.ValidUntil,
            offer.Status, offer.KeySellingPoint);
    }
}
