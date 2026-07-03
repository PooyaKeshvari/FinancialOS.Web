using FinancialOS.Web.Repositories;
using FinancialOS.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace FinancialOS.Web.Controllers;

public record TimelineEvent(DateTime Date, string Type, string Title, string Description, string Icon, string Color);

public class TimelineController(
    IDebtRepository debtRepository,
    IInvestmentRepository investmentRepository,
    IGoalRepository goalRepository,
    IDebtStrategyService debtStrategyService,
    IFinanceProfileRepository profileRepository) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var debts = await debtRepository.GetAllAsync(cancellationToken);
        var investments = await investmentRepository.GetAllAsync(cancellationToken);
        var goals = await goalRepository.GetAllAsync(cancellationToken);
        var profile = await profileRepository.GetAsync(cancellationToken);

        var events = new List<TimelineEvent>();

        // Debt start events
        foreach (var debt in debts)
        {
            events.Add(new TimelineEvent(
                debt.StartDate,
                "debt-start",
                $"Debt Taken: {debt.Name}",
                $"${debt.TotalAmount:N0} at {debt.InterestRate:F1}% annual interest, ${debt.MonthlyPayment:N0}/month",
                "bi-credit-card",
                "danger"));
        }

        // Debt projected payoff events
        var strategy = debtStrategyService.BuildStrategy(debts, DebtStrategyType.Avalanche);
        foreach (var line in strategy.Lines)
        {
            var payoffDate = line.EstimatedEndDate ?? DateTime.Today.AddMonths(line.MonthsToPayoff ?? 0);
            events.Add(new TimelineEvent(
                payoffDate,
                "debt-payoff",
                $"Projected Debt Freedom: {line.DebtName}",
                $"Paid off in {line.MonthsToPayoff} months — ${line.TotalInterestPaid:N0} total interest paid",
                "bi-check-circle",
                "success"));
        }

        // Investment events (no purchase date on entity — approximate with months ago spread)
        for (var idx = 0; idx < investments.Count; idx++)
        {
            var inv = investments[idx];
            var approxDate = DateTime.Today.AddMonths(-(investments.Count - idx));
            events.Add(new TimelineEvent(
                approxDate,
                "investment",
                $"Investment: {(string.IsNullOrEmpty(inv.Name) ? inv.AssetType.ToString() : inv.Name)}",
                $"${inv.AmountInvested:N0} in {inv.AssetType} — Expected {inv.ExpectedReturn * 100m:F1}% annual return",
                "bi-graph-up-arrow",
                "primary"));
        }

        // Goal events
        foreach (var goal in goals)
        {
            if (goal.IsAchieved)
            {
                events.Add(new TimelineEvent(
                    goal.TargetDate ?? DateTime.Today,
                    "goal-achieved",
                    $"Goal Achieved: {goal.Name}",
                    $"Saved ${goal.TargetAmount:N0} — {goal.Category}",
                    "bi-trophy",
                    "warning"));
            }
            else if (goal.TargetDate.HasValue)
            {
                events.Add(new TimelineEvent(
                    goal.TargetDate.Value,
                    "goal-target",
                    $"Goal Target: {goal.Name}",
                    $"Need ${goal.TargetAmount - goal.CurrentAmount:N0} more by {goal.TargetDate.Value:MMM yyyy}",
                    "bi-flag",
                    "info"));
            }
        }

        // Profile creation anchor
        events.Add(new TimelineEvent(
            DateTime.Today.AddYears(-1),
            "profile",
            "Financial OS Journey Began",
            $"Monthly income: ${profile.MonthlyIncome:N0} | Risk profile: {profile.RiskProfile}",
            "bi-rocket-takeoff",
            "secondary"));

        // Sort all events chronologically
        var sorted = events.OrderBy(e => e.Date).ToList();

        return View(sorted);
    }
}
