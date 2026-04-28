namespace OffersService.Application.DTOs;

public record CardRegistrationDto(
    Guid Id,
    Guid ApplicationId,
    string Last4Digits,
    string CardBrand,
    int PrimaryDebitDate,
    int SecondaryDebitDate,
    bool IsActive);
