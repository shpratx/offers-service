using OffersService.Application.DTOs;
using OffersService.Domain.Interfaces;
using MediatR;

namespace OffersService.Application.Queries;

public record GetContractQuery(Guid ApplicationId) : IRequest<ContractDto>;

public class GetContractQueryHandler(
    IContractRepository contractRepository) : IRequestHandler<GetContractQuery, ContractDto>
{
    public async Task<ContractDto> Handle(GetContractQuery request, CancellationToken ct)
    {
        var contract = await contractRepository.GetByApplicationIdAsync(request.ApplicationId, ct)
            ?? throw new InvalidOperationException("No contract found for this application.");

        return new ContractDto(
            contract.Id, contract.ApplicationId, contract.OfferId,
            contract.ContractType, contract.SignatureType, contract.SignedAt,
            contract.CoolingPeriodEndsAt, contract.Status);
    }
}
