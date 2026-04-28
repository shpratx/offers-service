using OffersService.Application.DTOs;
using OffersService.Domain.Entities;
using OffersService.Domain.Interfaces;
using MediatR;

namespace OffersService.Application.Commands;

public record GenerateOfferCommand(
    Guid ApplicationId,
    decimal ApprovedAmount,
    decimal ProfitRate,
    decimal AdminFeePercent,
    int Tenure,
    string? KeySellingPoint) : IRequest<OfferDto>;

public class GenerateOfferCommandHandler(
    IOfferRepository offerRepository) : IRequestHandler<GenerateOfferCommand, OfferDto>
{
    public async Task<OfferDto> Handle(GenerateOfferCommand request, CancellationToken ct)
    {
        var existing = await offerRepository.GetByApplicationIdAsync(request.ApplicationId, ct);
        if (existing is not null && existing.Status == "Generated")
            throw new InvalidOperationException("An active offer already exists for this application.");

        var amount = request.ApprovedAmount;
        var adminFee = Math.Round(amount * request.AdminFeePercent / 100m, 2);
        var vat = Math.Round(adminFee * 0.15m, 2);
        var net = amount - adminFee - vat;
        var monthly = Math.Round(amount * (1m + request.ProfitRate / 100m * request.Tenure / 12m) / request.Tenure, 2);
        var total = monthly * request.Tenure;
        var costOfCredit = total - amount;

        var offer = new Offer
        {
            ApplicationId = request.ApplicationId,
            Amount = amount,
            Tenure = request.Tenure,
            ProfitRatePercent = request.ProfitRate,
            AdminFeePercent = request.AdminFeePercent,
            AdminFeeAmount = adminFee,
            VatAmount = vat,
            MonthlyPayment = monthly,
            TotalRepayment = total,
            NetDisbursement = net,
            TotalCostOfCredit = costOfCredit,
            ValidUntil = DateTime.UtcNow.AddDays(30),
            KeySellingPoint = request.KeySellingPoint
        };

        await offerRepository.AddAsync(offer, ct);

        return new OfferDto(
            offer.Id, offer.ApplicationId, offer.Amount, offer.Tenure,
            offer.ProfitRatePercent, offer.AdminFeePercent, offer.AdminFeeAmount,
            offer.VatAmount, offer.MonthlyPayment, offer.TotalRepayment,
            offer.NetDisbursement, offer.TotalCostOfCredit, offer.ValidUntil,
            offer.Status, offer.KeySellingPoint);
    }
}
