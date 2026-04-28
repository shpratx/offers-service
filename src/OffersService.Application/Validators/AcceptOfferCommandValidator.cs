using OffersService.Application.Commands;
using FluentValidation;

namespace OffersService.Application.Validators;

public class AcceptOfferCommandValidator : AbstractValidator<AcceptOfferCommand>
{
    public AcceptOfferCommandValidator()
    {
        RuleFor(x => x.ApplicationId).NotEmpty();
        RuleFor(x => x.SignatureType).NotEmpty();
        RuleFor(x => x.SignatureData).NotEmpty();
    }
}
