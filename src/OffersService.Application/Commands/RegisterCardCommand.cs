using OffersService.Application.DTOs;
using OffersService.Domain.Entities;
using OffersService.Domain.Interfaces;
using MediatR;

namespace OffersService.Application.Commands;

public record RegisterCardCommand(
    Guid ApplicationId,
    string CardToken,
    string Last4Digits,
    string CardBrand,
    int SalaryDate) : IRequest<CardRegistrationDto>;

public class RegisterCardCommandHandler(
    IDebitCardRepository cardRepository) : IRequestHandler<RegisterCardCommand, CardRegistrationDto>
{
    public async Task<CardRegistrationDto> Handle(RegisterCardCommand request, CancellationToken ct)
    {
        var primaryDebitDate = request.SalaryDate;
        var secondaryDebitDate = (request.SalaryDate + 3) > 28 ? (request.SalaryDate + 3) % 28 : request.SalaryDate + 3;
        if (secondaryDebitDate == 0) secondaryDebitDate = 1;

        var card = new DebitCard
        {
            ApplicationId = request.ApplicationId,
            TokenReference = request.CardToken,
            Last4Digits = request.Last4Digits,
            CardBrand = request.CardBrand,
            SalaryDate = request.SalaryDate,
            PrimaryDebitDate = primaryDebitDate,
            SecondaryDebitDate = secondaryDebitDate
        };

        await cardRepository.AddAsync(card, ct);

        return new CardRegistrationDto(
            card.Id, card.ApplicationId, card.Last4Digits,
            card.CardBrand, card.PrimaryDebitDate, card.SecondaryDebitDate, card.IsActive);
    }
}
