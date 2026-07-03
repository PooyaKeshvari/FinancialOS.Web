using FinancialOS.Web.Domain.Entities;

namespace FinancialOS.Web.Services;

public class ScenarioService(IForecastService forecastService) : IScenarioService
{
    public ScenarioComparison Simulate(
        FinanceProfile profile,
        IReadOnlyList<Debt> debts,
        IReadOnlyList<Investment> investments,
        ScenarioInput input)
    {
        var baseForecast = forecastService.BuildForecast(profile, debts, investments, input.Months);

        var scenarioProfile = new FinanceProfile
        {
            MonthlyIncome = profile.MonthlyIncome + input.IncomeDelta,
            MonthlyExpenses = profile.MonthlyExpenses,
            RiskProfile = profile.RiskProfile,
            IncomeStabilityIndex = profile.IncomeStabilityIndex
        };

        var scenarioDebts = debts
            .Select(d => new Debt
            {
                Name = d.Name,
                TotalAmount = d.TotalAmount,
                InterestRate = d.InterestRate,
                MonthlyPayment = d.MonthlyPayment,
                StartDate = d.StartDate,
                EndDate = d.EndDate
            })
            .ToList();

        if (input.AddedDebt > 0m)
        {
            scenarioDebts.Add(new Debt
            {
                Name = "Scenario Added Debt",
                TotalAmount = input.AddedDebt,
                InterestRate = 10.0m,
                MonthlyPayment = Math.Max(input.AddedDebt * 0.04m, 120m),
                StartDate = DateTime.UtcNow.Date
            });
        }

        var scenarioInvestments = investments
            .Select(i => new Investment
            {
                AssetType = i.AssetType,
                AmountInvested = i.AmountInvested + Math.Max(0m, input.MonthlyInvestmentDelta * input.Months),
                ExpectedReturn = i.ExpectedReturn,
                RealizedProfitLoss = i.RealizedProfitLoss
            })
            .ToList();

        var simulated = forecastService.BuildForecast(scenarioProfile, scenarioDebts, scenarioInvestments, input.Months);

        var baselineResult = ToScenarioResult(baseForecast);
        var simulatedResult = ToScenarioResult(simulated);

        return new ScenarioComparison(
            baselineResult,
            simulatedResult,
            decimal.Round(simulatedResult.FinalNetWorth - baselineResult.FinalNetWorth, 2, MidpointRounding.AwayFromZero),
            decimal.Round(simulatedResult.FinalLiabilities - baselineResult.FinalLiabilities, 2, MidpointRounding.AwayFromZero));
    }

    private static ScenarioResult ToScenarioResult(ForecastResult forecast)
    {
        var final = forecast.Timeline.Last();
        var avgCashflow = forecast.Timeline.Average(p => p.Cashflow);

        return new ScenarioResult(
            final.NetWorth,
            final.Liabilities,
            final.Assets,
            decimal.Round(avgCashflow, 2, MidpointRounding.AwayFromZero));
    }
}
