namespace OffersService.Application.DTOs;

public record ContractDto(
    Guid Id,
    Guid ApplicationId,
    Guid OfferId,
    string ContractType,
    string SignatureType,
    DateTime SignedAt,
    DateTime CoolingPeriodEndsAt,
    string Status);
