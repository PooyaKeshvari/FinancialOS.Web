namespace FinancialOS.Web.Domain.Entities;

public class ExpenseItem
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public DateTime ExpenseDate { get; set; }

    public decimal OpportunityCostRate { get; set; } = 0.08m;
}
