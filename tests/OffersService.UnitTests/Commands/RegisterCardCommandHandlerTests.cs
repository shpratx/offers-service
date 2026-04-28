using OffersService.Application.Commands;
using OffersService.Domain.Entities;
using OffersService.Domain.Interfaces;
using FluentAssertions;
using NSubstitute;

namespace OffersService.UnitTests.Commands;

public class RegisterCardCommandHandlerTests
{
    private readonly IDebitCardRepository _cardRepo = Substitute.For<IDebitCardRepository>();
    private readonly RegisterCardCommandHandler _handler;

    public RegisterCardCommandHandlerTests()
    {
        _handler = new RegisterCardCommandHandler(_cardRepo);
    }

    [Fact]
    public async Task TokenStored_Successfully()
    {
        var cmd = new RegisterCardCommand(Guid.NewGuid(), "tok_abc123", "4321", "Visa", 15);
        var result = await _handler.Handle(cmd, CancellationToken.None);

        result.Last4Digits.Should().Be("4321");
        result.CardBrand.Should().Be("Visa");
        result.IsActive.Should().BeTrue();
        await _cardRepo.Received(1).AddAsync(Arg.Is<DebitCard>(c => c.TokenReference == "tok_abc123"), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DualDebitDateCalculation()
    {
        var cmd = new RegisterCardCommand(Guid.NewGuid(), "tok_abc123", "4321", "Visa", 15);
        var result = await _handler.Handle(cmd, CancellationToken.None);

        result.PrimaryDebitDate.Should().Be(15);
        result.SecondaryDebitDate.Should().Be(18);
    }

    [Fact]
    public async Task MonthEndWrap_28To1()
    {
        // SalaryDate=28, secondary = (28+3) % 28 = 3
        var cmd = new RegisterCardCommand(Guid.NewGuid(), "tok_abc123", "4321", "Visa", 28);
        var result = await _handler.Handle(cmd, CancellationToken.None);

        result.PrimaryDebitDate.Should().Be(28);
        result.SecondaryDebitDate.Should().Be(3);
    }
}
