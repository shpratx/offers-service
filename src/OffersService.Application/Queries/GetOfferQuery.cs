using OffersService.Application.DTOs;
using OffersService.Domain.Interfaces;
using MediatR;

namespace OffersService.Application.Queries;

public record GetOfferQuery(Guid ApplicationId) : IRequest<OfferDto>;

public class GetOfferQueryHandler(
    IOfferRepository offerRepository) : IRequestHandler<GetOfferQuery, OfferDto>
{
    public async Task<OfferDto> Handle(GetOfferQuery request, CancellationToken ct)
    {
        var offer = await offerRepository.GetByApplicationIdAsync(request.ApplicationId, ct)
            ?? throw new InvalidOperationException("No offer found for this application.");

        return new OfferDto(
            offer.Id, offer.ApplicationId, offer.Amount, offer.Tenure,
            offer.ProfitRatePercent, offer.AdminFeePercent, offer.AdminFeeAmount,
            offer.VatAmount, offer.MonthlyPayment, offer.TotalRepayment,
            offer.NetDisbursement, offer.TotalCostOfCredit, offer.ValidUntil,
            offer.Status, offer.KeySellingPoint);
    }
}
