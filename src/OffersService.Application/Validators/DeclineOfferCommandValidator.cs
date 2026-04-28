using OffersService.Application.Commands;
using FluentValidation;

namespace OffersService.Application.Validators;

public class DeclineOfferCommandValidator : AbstractValidator<DeclineOfferCommand>
{
    public DeclineOfferCommandValidator()
    {
        RuleFor(x => x.ApplicationId).NotEmpty();
    }
}
