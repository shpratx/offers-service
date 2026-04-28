namespace OffersService.Application.DTOs;

public record DisbursementDto(
    Guid Id,
    Guid ApplicationId,
    decimal GrossAmount,
    decimal AdminFee,
    decimal VatOnAdminFee,
    decimal NetAmount,
    string Status,
    string? BankReference,
    DateTime? DisbursedAt,
    DateTime FirstPaymentDate,
    decimal MonthlyPayment);
