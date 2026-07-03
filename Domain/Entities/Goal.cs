using FinancialOS.Web.Domain.Enums;

namespace FinancialOS.Web.Domain.Entities;

public class Goal
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public GoalCategory Category { get; set; }

    public decimal TargetAmount { get; set; }

    public decimal CurrentAmount { get; set; }

    public DateTime? TargetDate { get; set; }

    public bool IsAchieved { get; set; }

    public string? Notes { get; set; }
}
