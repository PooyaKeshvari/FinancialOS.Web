using FinancialOS.Web.Domain.Entities;

namespace FinancialOS.Web.Services;

public record GoalProjection(
    Goal Goal,
    decimal ProgressPercent,
    decimal Remaining,
    decimal RequiredMonthlySavings,
    int? MonthsToGoal,
    DateTime? ProjectedDate,
    bool OnTrack,
    string Rule72Summary);

public interface IGoalService
{
    IReadOnlyList<GoalProjection> ProjectAll(IReadOnlyList<Goal> goals, decimal availableMonthlySavings);
}
