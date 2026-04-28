using OffersService.Application.Commands;
using FluentValidation;

namespace OffersService.Application.Validators;

public class GenerateOfferCommandValidator : AbstractValidator<GenerateOfferCommand>
{
    public GenerateOfferCommandValidator()
    {
        RuleFor(x => x.ApplicationId).NotEmpty();
        RuleFor(x => x.ApprovedAmount).GreaterThan(0);
        RuleFor(x => x.ProfitRate).GreaterThan(0);
        RuleFor(x => x.AdminFeePercent).GreaterThanOrEqualTo(0);
        RuleFor(x => x.Tenure).GreaterThan(0);
    }
}
