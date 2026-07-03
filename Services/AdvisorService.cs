using FinancialOS.Web.Domain.Entities;

namespace FinancialOS.Web.Services;

public class AdvisorService : IAdvisorService
{
    public IReadOnlyList<AdvisorRecommendation> BuildRecommendations(
        FinanceProfile profile,
        IReadOnlyList<Debt> debts,
        IReadOnlyList<Investment> investments,
        EmergencyFundResult emergencyFund,
        RiskReport riskReport,
        CashflowPlan cashflowPlan)
    {
        var recommendations = new List<AdvisorRecommendation>();

        var monthlyDebtPayments = debts.Sum(d => d.MonthlyPayment);
        var dti = profile.MonthlyIncome > 0 ? monthlyDebtPayments / profile.MonthlyIncome : 1m;
        var totalDebt = debts.Sum(d => d.TotalAmount);
        var totalAssets = investments.Sum(i => i.AmountInvested + i.RealizedProfitLoss);
        var netWorth = totalAssets - totalDebt;
        var savingsRate = profile.MonthlyIncome > 0
            ? (profile.MonthlyIncome - profile.MonthlyExpenses - monthlyDebtPayments) / profile.MonthlyIncome
            : 0m;

        // 1. Spending >= income
        if (profile.MonthlyExpenses >= profile.MonthlyIncome)
        {
            recommendations.Add(new AdvisorRecommendation(
                "Expenses meet or exceed income",
                $"Monthly outflow (${profile.MonthlyExpenses:N0}) ≥ monthly income (${profile.MonthlyIncome:N0}). You are spending into debt or depleting savings.",
                "Identify and cut the three largest non-essential expense categories immediately. Target a minimum 10% spending reduction.",
                "High"));
        }

        // 2. Negative net worth
        if (netWorth < 0)
        {
            recommendations.Add(new AdvisorRecommendation(
                "Negative net worth",
                $"Liabilities exceed assets by ${Math.Abs(netWorth):N0}. Building long-term wealth is impossible until this gap closes.",
                "Freeze discretionary spending and route every available dollar to the highest-rate debt. Review this weekly.",
                "High"));
        }

        // 3. High-interest debt acceleration
        var highInterestDebt = debts
            .Where(d => d.InterestRate >= 12m)
            .OrderByDescending(d => d.InterestRate)
            .FirstOrDefault();

        if (highInterestDebt is not null)
        {
            recommendations.Add(new AdvisorRecommendation(
                "Accelerate high-interest debt payoff",
                $"{highInterestDebt.Name} charges {highInterestDebt.InterestRate:F1}% annual interest — higher than almost any investment return you can reliably achieve.",
                "Route at least 60% of surplus cashflow to this debt each month until it is fully eliminated (Avalanche strategy).",
                "High"));
        }

        // 4. High debt-to-income ratio
        if (dti > 0.43m)
        {
            recommendations.Add(new AdvisorRecommendation(
                "Debt-to-income ratio exceeds safe threshold",
                $"Monthly debt payments consume {dti * 100m:F1}% of income. The safe ceiling is 43%; yours exceeds it, limiting financial flexibility.",
                "Negotiate lower rates or extended terms on existing debt, and pause new borrowing until DTI falls below 36%.",
                "High"));
        }
        else if (dti > 0.36m)
        {
            recommendations.Add(new AdvisorRecommendation(
                "Debt-to-income ratio approaching limit",
                $"Monthly debt payments are {dti * 100m:F1}% of income. Approaching the 43% danger zone.",
                "Avoid taking on new debt. Direct at least $200/month extra to your highest-rate debt.",
                "Medium"));
        }

        // 5. Emergency fund
        if (emergencyFund.MonthsOfSurvival < 3m)
        {
            recommendations.Add(new AdvisorRecommendation(
                "Build emergency fund immediately",
                $"Current cash runway is {emergencyFund.MonthsOfSurvival:F1} months. Below 3 months is a critical vulnerability — one job loss or medical bill creates a debt spiral.",
                "Temporarily redirect 20% of investment contributions to a liquid savings account until you reach 3–6 months of expenses.",
                "High"));
        }
        else if (emergencyFund.MonthsOfSurvival < 6m)
        {
            recommendations.Add(new AdvisorRecommendation(
                "Strengthen emergency fund",
                $"Runway of {emergencyFund.MonthsOfSurvival:F1} months is above the critical floor but below the resilient 6-month target.",
                "Continue building liquid reserves. Avoid touching this fund for non-emergencies.",
                "Medium"));
        }

        // 6. Negative cashflow buffer
        if (cashflowPlan.Buffer < 0m)
        {
            recommendations.Add(new AdvisorRecommendation(
                "Stop negative-buffer drift",
                "Your planned allocation exceeds income after essential obligations, meaning the plan itself is overspending.",
                "Reduce discretionary spending by 10–15% and cap debt prepayments to eliminate the negative buffer.",
                "Medium"));
        }

        // 7. Low savings rate
        if (savingsRate < 0.10m && savingsRate >= 0m && profile.MonthlyExpenses < profile.MonthlyIncome)
        {
            recommendations.Add(new AdvisorRecommendation(
                "Savings rate below 10%",
                $"You are retaining {savingsRate * 100m:F1}% of income after expenses and debt. Financial independence typically requires 20–30%.",
                "Automate a transfer of at least 10% of your net income to savings on payday — before you can spend it.",
                "Medium"));
        }

        // 8. No investments
        if (!investments.Any())
        {
            recommendations.Add(new AdvisorRecommendation(
                "No investment portfolio detected",
                "Without investments, your net worth grows only from income savings. Inflation silently erodes idle cash by ~3–4% annually.",
                "Start with a low-cost broad-market index fund. Even $100/month compounding at 8% over 30 years = $150,000.",
                "Medium"));
        }

        // 9. Portfolio risk mismatch
        if (investments.Any())
        {
            var riskyAssets = investments
                .Where(i => i.ExpectedReturn >= 0.12m)
                .Sum(i => i.AmountInvested);
            var totalInvested = Math.Max(investments.Sum(i => i.AmountInvested), 1m);
            var riskyShare = riskyAssets / totalInvested;

            if (profile.RiskProfile == Domain.Enums.RiskProfile.Low && riskyShare > 0.35m)
            {
                recommendations.Add(new AdvisorRecommendation(
                    "Portfolio risk misaligned with profile",
                    $"High-volatility assets represent {riskyShare * 100m:F1}% of invested capital while your risk profile is Low. A downturn could cause outsized losses.",
                    "Rebalance toward bonds, gold, or cash reserve to bring high-volatility exposure below 30%.",
                    "Medium"));
            }

            // 10. Diversification
            var assetTypeCount = investments.Select(i => i.AssetType).Distinct().Count();
            if (assetTypeCount < 3)
            {
                recommendations.Add(new AdvisorRecommendation(
                    "Low portfolio diversification",
                    $"Investments span only {assetTypeCount} asset class(es). Concentrated portfolios amplify drawdown risk — a single sector crash can wipe out years of gains.",
                    "Spread capital across at least 3 distinct asset classes (e.g., stocks, bonds, and a real asset like gold or real estate).",
                    "Medium"));
            }
        }

        // 11. Overall stability score
        if (riskReport.FinancialStabilityScore < 40)
        {
            recommendations.Add(new AdvisorRecommendation(
                "Financial stability is critically low",
                $"Composite score is {riskReport.FinancialStabilityScore}/100. You are highly vulnerable to any income disruption.",
                "Prioritize in order: (1) eliminate negative cashflow, (2) build 2-month emergency fund, (3) pay highest-rate debt.",
                "High"));
        }
        else if (riskReport.FinancialStabilityScore < 60)
        {
            recommendations.Add(new AdvisorRecommendation(
                "Raise financial stability score",
                $"Composite score is {riskReport.FinancialStabilityScore}/100. Moderate vulnerability to income shocks remains.",
                "Focus on debt reduction and increasing emergency runway to move into the stable range (60+).",
                "Medium"));
        }

        // Default: no issues
        if (recommendations.Count == 0)
        {
            recommendations.Add(new AdvisorRecommendation(
                "Maintain current trajectory",
                "No critical stress signals detected across debt, cashflow, reserves, or risk profile.",
                "Continue automated investing while reviewing debt terms quarterly. Consider increasing savings rate by 2% each year.",
                "Info"));
        }

        // Sort: High → Medium → Low → Info
        return recommendations
            .OrderBy(r => r.Severity switch { "High" => 0, "Medium" => 1, "Low" => 2, _ => 3 })
            .ToList();
    }
}
