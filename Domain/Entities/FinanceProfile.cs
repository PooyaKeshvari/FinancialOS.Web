using FinancialOS.Web.Domain.Enums;

namespace FinancialOS.Web.Domain.Entities;

public class FinanceProfile
{
    public int Id { get; set; }

    public decimal MonthlyIncome { get; set; }

    public decimal MonthlyExpenses { get; set; }

    public RiskProfile RiskProfile { get; set; }

    public int IncomeStabilityIndex { get; set; } = 70;
}
