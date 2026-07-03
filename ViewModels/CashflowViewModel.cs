using FinancialOS.Web.Domain.Entities;
using FinancialOS.Web.Services;

namespace FinancialOS.Web.ViewModels;

public class CashflowViewModel
{
    public required FinanceProfile Profile { get; set; }

    public required CashflowPlan Plan { get; set; }

    public required EmergencyFundResult EmergencyFund { get; set; }

    public required IReadOnlyList<OpportunityCostResult> OpportunityCosts { get; set; }
}
