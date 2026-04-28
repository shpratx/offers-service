namespace OffersService.Application.DTOs;

public record OfferDto(
    Guid Id,
    Guid ApplicationId,
    decimal Amount,
    int Tenure,
    decimal ProfitRatePercent,
    decimal AdminFeePercent,
    decimal AdminFeeAmount,
    decimal VatAmount,
    decimal MonthlyPayment,
    decimal TotalRepayment,
    decimal NetDisbursement,
    decimal TotalCostOfCredit,
    DateTime ValidUntil,
    string Status,
    string? KeySellingPoint);
