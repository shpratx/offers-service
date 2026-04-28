using OffersService.Application.Commands;
using FluentValidation;

namespace OffersService.Application.Validators;

public class RegisterCardCommandValidator : AbstractValidator<RegisterCardCommand>
{
    public RegisterCardCommandValidator()
    {
        RuleFor(x => x.ApplicationId).NotEmpty();
        RuleFor(x => x.CardToken).NotEmpty();
        RuleFor(x => x.Last4Digits).NotEmpty().Length(4);
        RuleFor(x => x.CardBrand).NotEmpty();
        RuleFor(x => x.SalaryDate).InclusiveBetween(1, 28);
    }
}
