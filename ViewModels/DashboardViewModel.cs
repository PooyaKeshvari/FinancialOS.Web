using FinancialOS.Web.Services;

namespace FinancialOS.Web.ViewModels;

public class DashboardViewModel
{
    public required DashboardSnapshot Snapshot { get; set; }

    public required IReadOnlyList<AdvisorRecommendation> TopRecommendations { get; set; }

    public DateTime? DebtFreedomDate { get; set; }

    public int? MonthsToDebtFreedom { get; set; }

    public decimal TotalInterestRemaining { get; set; }
}
