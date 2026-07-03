using FinancialOS.Web.Domain.Entities;

namespace FinancialOS.Web.Services;

public interface IOpportunityCostService
{
    IReadOnlyList<OpportunityCostResult> Calculate(IReadOnlyList<ExpenseItem> expenses, int years);
}
