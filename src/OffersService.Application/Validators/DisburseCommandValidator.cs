using OffersService.Application.Commands;
using FluentValidation;

namespace OffersService.Application.Validators;

public class DisburseCommandValidator : AbstractValidator<DisburseCommand>
{
    public DisburseCommandValidator()
    {
        RuleFor(x => x.ApplicationId).NotEmpty();
    }
}
