using OffersService.Application.Commands;
using OffersService.Domain.Entities;
using OffersService.Domain.Interfaces;
using FluentAssertions;
using NSubstitute;

namespace OffersService.UnitTests.Commands;

public class DisburseCommandHandlerTests
{
    private readonly IOfferRepository _offerRepo = Substitute.For<IOfferRepository>();
    private readonly IDisbursementRepository _disbursementRepo = Substitute.For<IDisbursementRepository>();
    private readonly DisburseCommandHandler _handler;

    public DisburseCommandHandlerTests()
    {
        _handler = new DisburseCommandHandler(_offerRepo, _disbursementRepo);
    }

    [Fact]
    public async Task NetCalculation_PennyAccurate()
    {
        var appId = Guid.NewGuid();
        // gross=50000, adminFee=500, vat=75 => net=49425
        _offerRepo.GetByApplicationIdAsync(appId, Arg.Any<CancellationToken>())
            .Returns(new Offer
            {
                ApplicationId = appId, Status = "Accepted", Amount = 50000m,
                AdminFeeAmount = 500m, VatAmount = 75m, MonthlyPayment = 4666.67m
            });

        var result = await _handler.Handle(new DisburseCommand(appId), CancellationToken.None);

        result.GrossAmount.Should().Be(50000m);
        result.AdminFee.Should().Be(500m);
        result.VatOnAdminFee.Should().Be(75m);
        result.NetAmount.Should().Be(49425m);
    }

    [Fact]
    public async Task Disbursement_CompletesSuccessfully()
    {
        var appId = Guid.NewGuid();
        _offerRepo.GetByApplicationIdAsync(appId, Arg.Any<CancellationToken>())
            .Returns(new Offer
            {
                ApplicationId = appId, Status = "Accepted", Amount = 50000m,
                AdminFeeAmount = 500m, VatAmount = 75m, MonthlyPayment = 4666.67m
            });

        var result = await _handler.Handle(new DisburseCommand(appId), CancellationToken.None);

        result.Status.Should().Be("Completed");
        result.BankReference.Should().StartWith("BNF-");
        result.DisbursedAt.Should().NotBeNull();
        await _disbursementRepo.Received(1).AddAsync(Arg.Any<Disbursement>(), Arg.Any<CancellationToken>());
        await _disbursementRepo.Received(1).UpdateAsync(Arg.Any<Disbursement>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task Disbursement_FailsIfOfferNotAccepted()
    {
        var appId = Guid.NewGuid();
        _offerRepo.GetByApplicationIdAsync(appId, Arg.Any<CancellationToken>())
            .Returns(new Offer { ApplicationId = appId, Status = "Generated", Amount = 50000m });

        var act = () => _handler.Handle(new DisburseCommand(appId), CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*accepted*");
    }
}
