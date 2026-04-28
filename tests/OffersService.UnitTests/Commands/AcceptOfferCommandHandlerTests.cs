using OffersService.Application.Commands;
using OffersService.Domain.Entities;
using OffersService.Domain.Interfaces;
using FluentAssertions;
using NSubstitute;

namespace OffersService.UnitTests.Commands;

public class AcceptOfferCommandHandlerTests
{
    private readonly IOfferRepository _offerRepo = Substitute.For<IOfferRepository>();
    private readonly IContractRepository _contractRepo = Substitute.For<IContractRepository>();
    private readonly AcceptOfferCommandHandler _handler;

    public AcceptOfferCommandHandlerTests()
    {
        _handler = new AcceptOfferCommandHandler(_offerRepo, _contractRepo);
    }

    [Fact]
    public async Task ValidAccept_CreatesContract()
    {
        var appId = Guid.NewGuid();
        _offerRepo.GetByApplicationIdAsync(appId, Arg.Any<CancellationToken>())
            .Returns(new Offer { ApplicationId = appId, Status = "Generated", ValidUntil = DateTime.UtcNow.AddDays(10) });

        var cmd = new AcceptOfferCommand(appId, "Electronic", "sig-data-123");
        var result = await _handler.Handle(cmd, CancellationToken.None);

        result.ApplicationId.Should().Be(appId);
        result.ContractType.Should().Be("Tawarruq");
        result.SignatureType.Should().Be("Electronic");
        result.Status.Should().Be("Signed");
        await _contractRepo.Received(1).AddAsync(Arg.Any<Contract>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task ExpiredOffer_ThrowsException()
    {
        var appId = Guid.NewGuid();
        _offerRepo.GetByApplicationIdAsync(appId, Arg.Any<CancellationToken>())
            .Returns(new Offer { ApplicationId = appId, Status = "Generated", ValidUntil = DateTime.UtcNow.AddDays(-1) });

        var cmd = new AcceptOfferCommand(appId, "Electronic", "sig-data-123");
        var act = () => _handler.Handle(cmd, CancellationToken.None);

        await act.Should().ThrowAsync<InvalidOperationException>().WithMessage("*expired*");
    }

    [Fact]
    public async Task CoolingOffPeriod_Starts24HoursFromNow()
    {
        var appId = Guid.NewGuid();
        _offerRepo.GetByApplicationIdAsync(appId, Arg.Any<CancellationToken>())
            .Returns(new Offer { ApplicationId = appId, Status = "Generated", ValidUntil = DateTime.UtcNow.AddDays(10) });

        var cmd = new AcceptOfferCommand(appId, "Electronic", "sig-data-123");
        var result = await _handler.Handle(cmd, CancellationToken.None);

        result.CoolingPeriodEndsAt.Should().BeCloseTo(DateTime.UtcNow.AddHours(24), TimeSpan.FromSeconds(5));
    }
}
