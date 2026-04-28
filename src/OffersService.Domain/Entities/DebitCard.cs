namespace OffersService.Domain.Entities;

public class DebitCard
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ApplicationId { get; set; }
    public string TokenReference { get; set; } = string.Empty;
    public string Last4Digits { get; set; } = string.Empty;
    public string CardBrand { get; set; } = string.Empty;
    public bool Is3dsVerified { get; set; }
    public int SalaryDate { get; set; }
    public int PrimaryDebitDate { get; set; }
    public int SecondaryDebitDate { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public bool IsDeleted { get; set; }
}
