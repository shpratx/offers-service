using OffersService.Application.Commands;
using OffersService.Domain.Entities;
using OffersService.Domain.Interfaces;
using FluentAssertions;
using NSubstitute;

namespace OffersService.UnitTests.Commands;

public class CancelOfferCommandHandlerTests
{
    private readonly IOfferRepository _offerRepo = Substitute.For<IOfferRepository>();
    private readonly IContractRepository _contractRepo = Substitute.For<IContractRepository>();
    private readonly CancelOfferCommandHandler _handler;

    public CancelOfferCommandHandlerTests()
    {
        _handler = new CancelOfferCommandHandler(_offerRepo, _contractRepo);
    }

    [Fact]
    public async Task ValidCancel_DuringCoolingOff()
    {
        var appId = Guid.NewGuid();
        var offerId = Guid.NewGuid();
        _contractRepo.GetByApplicationIdAsync(appId, Arg.Any<CancellationToken>())
            .Returns(new Contract { ApplicationId = appId, OfferId = offerId, CoolingPeriodEndsAt = DateTime.UtcNow.AddHours(12) });
        _offerRepo.GetByApplicationIdAsync(appId, Arg.Any<CancellationToken>())
            .Returns(new Offer { ApplicationId = appId, Id = offerId, Status = "Accepted" });

        var result = await _handler.Handle(new CancelOfferCommand(appId), CancellationToken.None);

        result.Status.Should().Be("Cancelled");
        await _offerRepo.Received(1).UpdateAsync(Arg.Is<Offer>(o => o.Status == "Voided"), Arg.Any<CancellationToken>());
        await _contractRepo.Received(1).UpdateAsync(Arg.Is<Contract>(c => c.Status == "Cancelled"), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task RejectCancel_AfterCoolingOffExpired()
    {
        var appId = Guid.NewGuid();
        _contractRepo.GetByApplicationIdAsync(appId, Arg.Any<CancellationToken>())
            .Returns(new Contract { ApplicationId = appId, CoolingPeriodEndsAt = DateTime.UtcNow.AddHours(-1) });

        var act = () => _handler.Handle(new CancelOfferCommand(appId), CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*Cooling-off period has expired*");
    }
}
