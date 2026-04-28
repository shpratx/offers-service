using OffersService.Application.Commands;
using OffersService.Domain.Entities;
using OffersService.Domain.Interfaces;
using FluentAssertions;
using NSubstitute;

namespace OffersService.UnitTests.Commands;

public class GenerateOfferCommandHandlerTests
{
    private readonly IOfferRepository _offerRepo = Substitute.For<IOfferRepository>();
    private readonly GenerateOfferCommandHandler _handler;

    public GenerateOfferCommandHandlerTests()
    {
        _handler = new GenerateOfferCommandHandler(_offerRepo);
    }

    [Fact]
    public async Task CorrectCalculation_PennyAccurate()
    {
        // amount=50000, profitRate=12, adminFeePercent=1, tenure=12
        // adminFee = 50000 * 1 / 100 = 500.00
        // vat = 500 * 0.15 = 75.00
        // net = 50000 - 500 - 75 = 49425.00
        // monthly = 50000 * (1 + 12/100 * 12/12) / 12 = 50000 * 1.12 / 12 = 4666.67
        // total = 4666.67 * 12 = 56000.04
        // costOfCredit = 56000.04 - 50000 = 6000.04
        _offerRepo.GetByApplicationIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns((Offer?)null);

        var cmd = new GenerateOfferCommand(Guid.NewGuid(), 50000m, 12m, 1m, 12, null);
        var result = await _handler.Handle(cmd, CancellationToken.None);

        result.AdminFeeAmount.Should().Be(500.00m);
        result.VatAmount.Should().Be(75.00m);
        result.NetDisbursement.Should().Be(49425.00m);
        result.MonthlyPayment.Should().Be(4666.67m);
        result.TotalRepayment.Should().Be(56000.04m);
        result.TotalCostOfCredit.Should().Be(6000.04m);
        await _offerRepo.Received(1).AddAsync(Arg.Any<Offer>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task DuplicateOffer_ThrowsException()
    {
        var appId = Guid.NewGuid();
        _offerRepo.GetByApplicationIdAsync(appId, Arg.Any<CancellationToken>())
            .Returns(new Offer { ApplicationId = appId, Status = "Generated" });

        var cmd = new GenerateOfferCommand(appId, 50000m, 12m, 1m, 12, null);
        var act = () => _handler.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*already exists*");
    }

    [Fact]
    public async Task ValidUntil_Is30DaysFromNow()
    {
        _offerRepo.GetByApplicationIdAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns((Offer?)null);

        var cmd = new GenerateOfferCommand(Guid.NewGuid(), 50000m, 12m, 1m, 12, null);
        var result = await _handler.Handle(cmd, CancellationToken.None);

        result.ValidUntil.Should().BeCloseTo(DateTime.UtcNow.AddDays(30), TimeSpan.FromSeconds(5));
    }
}
