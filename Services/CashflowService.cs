using FinancialOS.Web.Domain.Entities;
using FinancialOS.Web.Domain.Enums;

namespace FinancialOS.Web.Services;

public class CashflowService : ICashflowService
{
    public CashflowPlan BuildPlan(FinanceProfile profile)
    {
        var disposable = Math.Max(profile.MonthlyIncome - profile.MonthlyExpenses, 0m);

        var (needsPct, debtPct, investPct, lifePct) = profile.RiskProfile switch
        {
            RiskProfile.Low => (0.55m, 0.20m, 0.20m, 0.05m),
            RiskProfile.Medium => (0.50m, 0.20m, 0.20m, 0.10m),
            RiskProfile.High => (0.45m, 0.15m, 0.30m, 0.10m),
            _ => (0.50m, 0.20m, 0.20m, 0.10m)
        };

        var needs = decimal.Round(profile.MonthlyExpenses, 2, MidpointRounding.AwayFromZero);
        var debt = decimal.Round(disposable * debtPct, 2, MidpointRounding.AwayFromZero);
        var investment = decimal.Round(disposable * investPct, 2, MidpointRounding.AwayFromZero);
        var lifestyle = decimal.Round(disposable * lifePct, 2, MidpointRounding.AwayFromZero);
        var buffer = decimal.Round(profile.MonthlyIncome - (needs + debt + investment + lifestyle), 2, MidpointRounding.AwayFromZero);

        return new CashflowPlan(needs, debt, investment, lifestyle, buffer);
    }
}
