namespace OffersService.Domain.Entities;

public class Disbursement
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ApplicationId { get; set; }
    public decimal GrossAmount { get; set; }
    public decimal AdminFee { get; set; }
    public decimal VatOnAdminFee { get; set; }
    public decimal NetAmount { get; set; }
    public string Status { get; set; } = "Initiated";
    public string? BankReference { get; set; }
    public DateTime? DisbursedAt { get; set; }
    public DateTime FirstPaymentDate { get; set; }
    public decimal MonthlyPayment { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public bool IsDeleted { get; set; }
}
