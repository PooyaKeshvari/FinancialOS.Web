using FinancialOS.Web.Domain.Entities;
using FinancialOS.Web.Services;

namespace FinancialOS.Web.ViewModels;

public class DebtsPageViewModel
{
    public required IReadOnlyList<Debt> Debts { get; set; }

    public required DebtStrategyResult Avalanche { get; set; }

    public required DebtStrategyResult Snowball { get; set; }

    public required Debt NewDebt { get; set; }

    public decimal ExtraMonthlyPayment { get; set; }
}
