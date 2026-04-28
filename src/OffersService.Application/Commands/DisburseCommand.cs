using OffersService.Application.DTOs;
using OffersService.Domain.Entities;
using OffersService.Domain.Interfaces;
using MediatR;

namespace OffersService.Application.Commands;

public record DisburseCommand(Guid ApplicationId) : IRequest<DisbursementDto>;

public class DisburseCommandHandler(
    IOfferRepository offerRepository,
    IDisbursementRepository disbursementRepository) : IRequestHandler<DisburseCommand, DisbursementDto>
{
    public async Task<DisbursementDto> Handle(DisburseCommand request, CancellationToken ct)
    {
        var offer = await offerRepository.GetByApplicationIdAsync(request.ApplicationId, ct)
            ?? throw new InvalidOperationException("No offer found for this application.");

        if (offer.Status != "Accepted")
            throw new InvalidOperationException("Offer must be accepted before disbursement.");

        var gross = offer.Amount;
        var adminFee = offer.AdminFeeAmount;
        var vat = offer.VatAmount;
        var net = gross - adminFee - vat;

        var disbursement = new Disbursement
        {
            ApplicationId = request.ApplicationId,
            GrossAmount = gross,
            AdminFee = adminFee,
            VatOnAdminFee = vat,
            NetAmount = net,
            BankReference = $"BNF-{Guid.NewGuid().ToString()[..8].ToUpperInvariant()}",
            FirstPaymentDate = DateTime.UtcNow.AddDays(30),
            MonthlyPayment = offer.MonthlyPayment
        };

        await disbursementRepository.AddAsync(disbursement, ct);

        disbursement.Status = "Completed";
        disbursement.DisbursedAt = DateTime.UtcNow;
        disbursement.UpdatedAt = DateTime.UtcNow;
        await disbursementRepository.UpdateAsync(disbursement, ct);

        return new DisbursementDto(
            disbursement.Id, disbursement.ApplicationId, disbursement.GrossAmount,
            disbursement.AdminFee, disbursement.VatOnAdminFee, disbursement.NetAmount,
            disbursement.Status, disbursement.BankReference, disbursement.DisbursedAt,
            disbursement.FirstPaymentDate, disbursement.MonthlyPayment);
    }
}
