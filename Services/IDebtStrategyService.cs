using FinancialOS.Web.Domain.Entities;

namespace FinancialOS.Web.Services;

public interface IDebtStrategyService
{
    int? CalculatePayoffMonths(decimal principal, decimal annualRate, decimal paymentAmount, int paymentFrequencyDays = 30);

    DebtStrategyResult BuildStrategy(IReadOnlyList<Debt> debts, DebtStrategyType strategyType, decimal extraMonthlyPayment = 0m);
}
