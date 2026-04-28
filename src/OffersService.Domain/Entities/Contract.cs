namespace OffersService.Domain.Entities;

public class Contract
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ApplicationId { get; set; }
    public Guid OfferId { get; set; }
    public string ContractType { get; set; } = "Tawarruq";
    public string SignatureType { get; set; } = string.Empty;
    public string SignatureData { get; set; } = string.Empty;
    public DateTime SignedAt { get; set; } = DateTime.UtcNow;
    public DateTime CoolingPeriodEndsAt { get; set; }
    public string Status { get; set; } = "Signed";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public bool IsDeleted { get; set; }
}
