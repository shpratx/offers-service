namespace OffersService.Domain.Entities;

public class Offer
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid ApplicationId { get; set; }
    public decimal Amount { get; set; }
    public int Tenure { get; set; }
    public decimal ProfitRatePercent { get; set; }
    public decimal AdminFeePercent { get; set; }
    public decimal AdminFeeAmount { get; set; }
    public decimal VatAmount { get; set; }
    public decimal MonthlyPayment { get; set; }
    public decimal TotalRepayment { get; set; }
    public decimal NetDisbursement { get; set; }
    public decimal TotalCostOfCredit { get; set; }
    public DateTime ValidUntil { get; set; }
    public string Status { get; set; } = "Generated";
    public string? KeySellingPoint { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public bool IsDeleted { get; set; }
}
