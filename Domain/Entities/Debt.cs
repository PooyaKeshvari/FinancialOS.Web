namespace FinancialOS.Web.Domain.Entities;

public class Debt
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal TotalAmount { get; set; }

    public decimal InterestRate { get; set; }

    public decimal MonthlyPayment { get; set; }

    public DateTime StartDate { get; set; }

    public DateTime? EndDate { get; set; }

    /// <summary>Days between payments. 30=monthly, 16=bi-weekly+, 7=weekly, 90=quarterly.</summary>
    public int PaymentFrequencyDays { get; set; } = 30;
}
