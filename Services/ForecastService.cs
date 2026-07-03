using FinancialOS.Web.Domain.Entities;

namespace FinancialOS.Web.Services;

public class ForecastService(ICashflowService cashflowService) : IForecastService
{
    public ForecastResult BuildForecast(FinanceProfile profile, IReadOnlyList<Debt> debts, IReadOnlyList<Investment> investments, int months)
    {
        var horizon = Math.Clamp(months, 12, 60);
        var timeline = new List<ForecastPoint>(horizon);

        var liabilities = debts.Sum(d => d.TotalAmount);
        var assets = investments.Sum(i => i.AmountInvested + i.RealizedProfitLoss);
        var averageAnnualReturn = investments.Count == 0 ? 0.04m : investments.Average(i => i.ExpectedReturn);
        var monthlyReturn = averageAnnualReturn / 12m;

        var plan = cashflowService.BuildPlan(profile);
        var debtPayment = Math.Max(plan.DebtRepayment, debts.Sum(d => d.MonthlyPayment));

        for (var month = 1; month <= horizon; month++)
        {
            var liabilityInterest = liabilities * 0.006m;
            liabilities = Math.Max(0m, liabilities + liabilityInterest - debtPayment);

            var contribution = Math.Max(plan.Investments + plan.Buffer * 0.4m, 0m);
            assets = assets + (assets * monthlyReturn) + contribution;

            var cashflow = profile.MonthlyIncome - profile.MonthlyExpenses - debtPayment + contribution;
            var netWorth = assets - liabilities;

            timeline.Add(new ForecastPoint(
                month,
                decimal.Round(assets, 2, MidpointRounding.AwayFromZero),
                decimal.Round(liabilities, 2, MidpointRounding.AwayFromZero),
                decimal.Round(netWorth, 2, MidpointRounding.AwayFromZero),
                decimal.Round(cashflow, 2, MidpointRounding.AwayFromZero)));
        }

        return new ForecastResult(horizon, timeline);
    }
}
