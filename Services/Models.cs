using FinancialOS.Web.Domain.Enums;

namespace FinancialOS.Web.Services;

public enum DebtStrategyType
{
    Avalanche,
    Snowball
}

public record DebtProjectionLine(string DebtName, int? MonthsToPayoff, DateTime? EstimatedEndDate, decimal TotalInterestPaid);

public record DebtStrategyResult(DebtStrategyType Strategy, int? TotalMonths, decimal TotalInterestPaid, IReadOnlyList<DebtProjectionLine> Lines);

public record CashflowPlan(decimal Needs, decimal DebtRepayment, decimal Investments, decimal Lifestyle, decimal Buffer);

public record ForecastPoint(int Month, decimal Assets, decimal Liabilities, decimal NetWorth, decimal Cashflow);

public record ForecastResult(int Months, IReadOnlyList<ForecastPoint> Timeline);

public record AdvisorRecommendation(string Title, string Why, string Action, string Severity);

public record EmergencyFundResult(decimal MonthlyBurnRate, decimal LiquidReserve, decimal MonthsOfSurvival, string RiskLevel);

public record RiskReport(int FinancialStabilityScore, decimal DebtRiskRatio, int IncomeStabilityIndex, string Summary);

public record OpportunityCostResult(string ExpenseName, decimal Amount, int Years, decimal FutureValue, decimal OpportunityCost);

public record ScenarioInput(int Months, decimal IncomeDelta, decimal AddedDebt, decimal MonthlyInvestmentDelta);

public record ScenarioResult(decimal FinalNetWorth, decimal FinalLiabilities, decimal FinalAssets, decimal AverageCashflow);

public record ScenarioComparison(ScenarioResult Baseline, ScenarioResult Simulated, decimal NetWorthDelta, decimal LiabilityDelta);

public record DashboardSnapshot(
    decimal TotalAssets,
    decimal TotalLiabilities,
    decimal NetWorth,
    decimal MonthlyCashflow,
    CashflowPlan CashflowPlan,
    RiskReport Risk,
    EmergencyFundResult EmergencyFund);
