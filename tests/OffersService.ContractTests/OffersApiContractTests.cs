using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc.Testing;

namespace OffersService.ContractTests;

public class OffersApiContractTests(WebApplicationFactory<Program> factory) : IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client = factory.CreateClient();

    [Fact]
    public async Task Generate_ReturnsOfferSchema()
    {
        var appId = Guid.NewGuid();
        var response = await _client.PostAsJsonAsync("/offers/generate", new
        {
            applicationId = appId,
            approvedAmount = 50000,
            profitRate = 12,
            adminFeePercent = 1,
            tenure = 12
        });

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        var data = body.GetProperty("data");
        data.GetProperty("id").GetString().Should().NotBeNullOrEmpty();
        data.GetProperty("amount").GetDecimal().Should().Be(50000m);
        data.GetProperty("monthlyPayment").GetDecimal().Should().BeGreaterThan(0);
        data.GetProperty("status").GetString().Should().Be("Generated");
    }

    [Fact]
    public async Task Offer_HasPcciFields()
    {
        var appId = Guid.NewGuid();
        var response = await _client.PostAsJsonAsync("/offers/generate", new
        {
            applicationId = appId,
            approvedAmount = 50000,
            profitRate = 12,
            adminFeePercent = 1,
            tenure = 12
        });

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        var data = body.GetProperty("data");
        data.GetProperty("adminFeeAmount").GetDecimal().Should().BeGreaterThan(0);
        data.GetProperty("vatAmount").GetDecimal().Should().BeGreaterThan(0);
        data.GetProperty("totalRepayment").GetDecimal().Should().BeGreaterThan(0);
        data.GetProperty("netDisbursement").GetDecimal().Should().BeGreaterThan(0);
        data.GetProperty("totalCostOfCredit").GetDecimal().Should().BeGreaterThan(0);
    }

    [Fact]
    public async Task Accept_ReturnsContractSchema()
    {
        var appId = Guid.NewGuid();
        await _client.PostAsJsonAsync("/offers/generate", new
        {
            applicationId = appId,
            approvedAmount = 50000,
            profitRate = 12,
            adminFeePercent = 1,
            tenure = 12
        });

        var response = await _client.PostAsJsonAsync("/offers/accept", new
        {
            applicationId = appId,
            signatureType = "Electronic",
            signatureData = "sig-data-abc"
        });

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        var data = body.GetProperty("data");
        data.GetProperty("contractType").GetString().Should().Be("Tawarruq");
        data.GetProperty("status").GetString().Should().Be("Signed");
        data.GetProperty("coolingPeriodEndsAt").GetString().Should().NotBeNullOrEmpty();
    }

    [Fact]
    public async Task CardRegister_ReturnsDebitDates()
    {
        var response = await _client.PostAsJsonAsync("/cards/register", new
        {
            applicationId = Guid.NewGuid(),
            cardToken = "tok_test123",
            last4Digits = "9876",
            cardBrand = "Mastercard",
            salaryDate = 15
        });

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        var data = body.GetProperty("data");
        data.GetProperty("primaryDebitDate").GetInt32().Should().Be(15);
        data.GetProperty("secondaryDebitDate").GetInt32().Should().Be(18);
    }

    [Fact]
    public async Task Health_ReturnsHealthy()
    {
        var response = await _client.GetAsync("/health");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("status").GetString().Should().Be("Healthy");
    }
}
