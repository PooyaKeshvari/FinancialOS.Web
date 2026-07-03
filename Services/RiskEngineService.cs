using FinancialOS.Web.Domain.Entities;

namespace FinancialOS.Web.Services;

public class RiskEngineService(IEmergencyFundService emergencyFundService) : IRiskEngineService
{
    public RiskReport CalculateRisk(FinanceProfile profile, IReadOnlyList<Debt> debts, IReadOnlyList<Investment> investments)
    {
        var annualIncome = profile.MonthlyIncome * 12m;
        var debtTotal = debts.Sum(d => d.TotalAmount);
        var debtRiskRatio = annualIncome == 0 ? 1m : decimal.Round(debtTotal / annualIncome, 4, MidpointRounding.AwayFromZero);

        var emergency = emergencyFundService.Analyze(profile, investments);
        var cashflowSurplus = profile.MonthlyIncome - profile.MonthlyExpenses;

        var score = 100;
        score -= (int)Math.Min(45m, debtRiskRatio * 100m * 0.5m);
        score += cashflowSurplus > 0 ? 10 : -20;
        score += (int)Math.Min(10m, emergency.MonthsOfSurvival * 2m);
        score += (int)Math.Round((profile.IncomeStabilityIndex - 50) * 0.2m, MidpointRounding.AwayFromZero);
        score = Math.Clamp(score, 0, 100);

        var summary = score switch
        {
            >= 80 => "Stable and resilient",
            >= 60 => "Stable with manageable risk",
            >= 40 => "Vulnerable to income shock",
            _ => "High financial stress"
        };

        return new RiskReport(score, debtRiskRatio, profile.IncomeStabilityIndex, summary);
    }
}
