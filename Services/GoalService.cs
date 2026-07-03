using FinancialOS.Web.Domain.Entities;

namespace FinancialOS.Web.Services;

public class GoalService : IGoalService
{
    public IReadOnlyList<GoalProjection> ProjectAll(IReadOnlyList<Goal> goals, decimal availableMonthlySavings)
    {
        return goals.Select(g => ProjectOne(g, availableMonthlySavings)).ToList();
    }

    private static GoalProjection ProjectOne(Goal goal, decimal monthlySavings)
    {
        var remaining = Math.Max(goal.TargetAmount - goal.CurrentAmount, 0m);
        var progressPct = goal.TargetAmount > 0
            ? decimal.Round(goal.CurrentAmount / goal.TargetAmount * 100m, 1)
            : 0m;

        int? monthsToGoal = null;
        DateTime? projectedDate = null;
        bool onTrack = false;

        if (remaining > 0 && monthlySavings > 0)
        {
            var months = (int)Math.Ceiling((double)(remaining / monthlySavings));
            monthsToGoal = months;
            projectedDate = DateTime.Today.AddMonths(months);

            if (goal.TargetDate.HasValue)
            {
                var monthsAvailable = (int)((goal.TargetDate.Value - DateTime.Today).TotalDays / 30.44);
                onTrack = months <= monthsAvailable;
            }
        }
        else if (remaining <= 0)
        {
            monthsToGoal = 0;
            projectedDate = DateTime.Today;
            onTrack = true;
        }

        var requiredMonthly = goal.TargetDate.HasValue && remaining > 0
            ? CalculateRequiredMonthly(remaining, goal.TargetDate.Value)
            : 0m;

        var rule72 = BuildRule72(goal);

        return new GoalProjection(goal, progressPct, remaining, requiredMonthly, monthsToGoal, projectedDate, onTrack, rule72);
    }

    private static decimal CalculateRequiredMonthly(decimal remaining, DateTime targetDate)
    {
        var months = (int)Math.Max((targetDate - DateTime.Today).TotalDays / 30.44, 1);
        return decimal.Round(remaining / months, 2, MidpointRounding.AwayFromZero);
    }

    private static string BuildRule72(Goal goal)
    {
        // Rule of 72 applied to goal growth assumptions for investment goals
        const decimal assumedAnnualReturn = 0.08m;
        var doublingYears = 72m / (assumedAnnualReturn * 100m);
        return $"At 8% annual return, your current ${goal.CurrentAmount:N0} doubles in {doublingYears:F1} years.";
    }
}
