using FinancialOS.Web.Domain.Entities;

namespace FinancialOS.Web.Services;

public class OpportunityCostService : IOpportunityCostService
{
    public IReadOnlyList<OpportunityCostResult> Calculate(IReadOnlyList<ExpenseItem> expenses, int years)
    {
        var horizon = Math.Clamp(years, 1, 30);

        return expenses
            .Select(expense =>
            {
                var fv = expense.Amount * (decimal)Math.Pow((double)(1m + expense.OpportunityCostRate), horizon);
                var opportunityCost = fv - expense.Amount;

                return new OpportunityCostResult(
                    expense.Name,
                    expense.Amount,
                    horizon,
                    decimal.Round(fv, 2, MidpointRounding.AwayFromZero),
                    decimal.Round(opportunityCost, 2, MidpointRounding.AwayFromZero));
            })
            .OrderByDescending(x => x.OpportunityCost)
            .ToList();
    }
}
