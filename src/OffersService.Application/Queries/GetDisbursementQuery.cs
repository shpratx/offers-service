using OffersService.Application.DTOs;
using OffersService.Domain.Interfaces;
using MediatR;

namespace OffersService.Application.Queries;

public record GetDisbursementQuery(Guid ApplicationId) : IRequest<DisbursementDto>;

public class GetDisbursementQueryHandler(
    IDisbursementRepository disbursementRepository) : IRequestHandler<GetDisbursementQuery, DisbursementDto>
{
    public async Task<DisbursementDto> Handle(GetDisbursementQuery request, CancellationToken ct)
    {
        var d = await disbursementRepository.GetByApplicationIdAsync(request.ApplicationId, ct)
            ?? throw new InvalidOperationException("No disbursement found for this application.");

        return new DisbursementDto(
            d.Id, d.ApplicationId, d.GrossAmount, d.AdminFee, d.VatOnAdminFee,
            d.NetAmount, d.Status, d.BankReference, d.DisbursedAt,
            d.FirstPaymentDate, d.MonthlyPayment);
    }
}
