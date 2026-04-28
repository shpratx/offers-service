using OffersService.Application.Commands;
using FluentValidation;

namespace OffersService.Application.Validators;

public class CancelOfferCommandValidator : AbstractValidator<CancelOfferCommand>
{
    public CancelOfferCommandValidator()
    {
        RuleFor(x => x.ApplicationId).NotEmpty();
    }
}
