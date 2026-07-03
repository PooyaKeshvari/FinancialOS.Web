using FinancialOS.Web.Domain.Entities;

namespace FinancialOS.Web.ViewModels;

public class InvestmentsPageViewModel
{
    public required IReadOnlyList<Investment> Investments { get; set; }

    public required Investment NewInvestment { get; set; }

    public decimal TotalInvested { get; set; }

    public decimal TotalRealizedPnL { get; set; }
}
