using FinancialOS.Web.Domain.Entities;

namespace FinancialOS.Web.Services;

public class DebtStrategyService : IDebtStrategyService
{
    public int? CalculatePayoffMonths(decimal principal, decimal annualRate, decimal paymentAmount, int paymentFrequencyDays = 30)
    {
        if (principal <= 0) return 0;

        var monthlyRate      = annualRate / 1200m;
        var effectiveMonthly = paymentAmount * (30m / Math.Max(paymentFrequencyDays, 1));

        if (effectiveMonthly <= 0 || (monthlyRate > 0 && effectiveMonthly <= principal * monthlyRate))
            return null;

        var balance = principal;
        var months  = 0;

        while (balance > 0 && months < 1200)
        {
            var interest = decimal.Round(balance * monthlyRate, 2, MidpointRounding.AwayFromZero);
            balance += interest;
            balance -= effectiveMonthly;
            months++;
        }

        return balance <= 0 ? months : null;
    }

    public DebtStrategyResult BuildStrategy(IReadOnlyList<Debt> debts, DebtStrategyType strategyType, decimal extraMonthlyPayment = 0m)
    {
        if (debts.Count == 0)
            return new DebtStrategyResult(strategyType, 0, 0m, Array.Empty<DebtProjectionLine>());

        var today = DateTime.Today;

        var cloned = debts
            .Select(d => new DebtState(d.Name, d.TotalAmount, d.InterestRate, d.MonthlyPayment, d.StartDate, d.PaymentFrequencyDays, d.EndDate, today))
            .ToList();

        OrderStates(cloned, strategyType);

        var totalInterest = 0m;
        var month         = 0;

        while (cloned.Any(c => c.Balance > 0m && !c.Closed) && month < 1200)
        {
            month++;

            foreach (var debt in cloned.Where(c => c.Balance > 0m && !c.Closed))
            {
                var monthlyRate = debt.InterestRate / 1200m;
                var interest    = decimal.Round(debt.Balance * monthlyRate, 2, MidpointRounding.AwayFromZero);

                // Payment doesn't cover monthly interest AND no hard deadline → freeze as non-payable
                if (monthlyRate > 0 && debt.EffectiveMonthlyPayment <= interest && !debt.HasDeadline)
                {
                    debt.Closed      = true;
                    debt.NonPayable  = true;
                    continue;
                }

                debt.Balance         += interest;
                debt.InterestAccrued += interest;
                totalInterest        += interest;

                var payment  = Math.Min(debt.EffectiveMonthlyPayment, debt.Balance);
                debt.Balance -= payment;

                if (debt.Balance <= 0m && debt.PayoffMonth is null)
                    debt.PayoffMonth = month;

                // Respect user-set EndDate: close the debt at its deadline regardless of remaining balance
                if (debt.HasDeadline && debt.PayoffMonth is null && month >= debt.DeadlineMonths)
                {
                    debt.PayoffMonth = month;
                    debt.Balance     = 0m; // exit simulation for this debt
                }
            }

            // Apply extra monthly payment to highest-priority active debt
            if (extraMonthlyPayment > 0m)
            {
                var active = cloned.Where(c => c.Balance > 0m && !c.Closed).ToList();
                OrderStates(active, strategyType);
                var target = active.FirstOrDefault();
                if (target is not null)
                {
                    var extra = Math.Min(extraMonthlyPayment, target.Balance);
                    target.Balance -= extra;
                    if (target.Balance <= 0m && target.PayoffMonth is null)
                        target.PayoffMonth = month;
                }
            }

            // Sync Closed flag once balance hits zero
            foreach (var d in cloned.Where(c => c.Balance <= 0m && !c.Closed))
                d.Closed = true;
        }

        var lines = cloned
            .OrderBy(c => c.NonPayable ? int.MaxValue : (c.PayoffMonth ?? int.MaxValue - 1))
            .Select(c => new DebtProjectionLine(
                c.Name,
                c.NonPayable ? null : c.PayoffMonth,
                c.NonPayable ? null : (c.PayoffMonth.HasValue
                    ? today.AddMonths(c.PayoffMonth.Value)
                    : null),
                c.NonPayable ? -1m : decimal.Round(c.InterestAccrued, 2, MidpointRounding.AwayFromZero)))
            .ToList();

        var anyNonPayable = cloned.Any(c => c.NonPayable);
        var anyUnresolved = cloned.Any(c => c.PayoffMonth is null && !c.NonPayable);

        return new DebtStrategyResult(
            strategyType,
            anyNonPayable || anyUnresolved ? null : cloned.Max(c => c.PayoffMonth),
            decimal.Round(totalInterest, 2, MidpointRounding.AwayFromZero),
            lines);
    }

    private static void OrderStates(List<DebtState> debts, DebtStrategyType strategyType)
    {
        if (strategyType == DebtStrategyType.Avalanche)
        {
            debts.Sort((a, b) => b.InterestRate == a.InterestRate
                ? a.Balance.CompareTo(b.Balance)
                : b.InterestRate.CompareTo(a.InterestRate));
            return;
        }

        debts.Sort((a, b) => a.Balance == b.Balance
            ? b.InterestRate.CompareTo(a.InterestRate)
            : a.Balance.CompareTo(b.Balance));
    }

    private sealed class DebtState(
        string name, decimal balance, decimal interestRate, decimal paymentAmount,
        DateTime startDate, int paymentFrequencyDays, DateTime? endDate, DateTime today)
    {
        public string  Name                  { get; }      = name;
        public decimal Balance               { get; set; } = balance;
        public decimal InterestRate          { get; }      = interestRate;
        public DateTime StartDate            { get; }      = startDate;
        public decimal InterestAccrued       { get; set; }
        public int?    PayoffMonth           { get; set; }
        public bool    NonPayable            { get; set; }
        public bool    Closed                { get; set; }

        public decimal EffectiveMonthlyPayment { get; } =
            paymentAmount * (30m / Math.Max(paymentFrequencyDays, 1));

        // Months from today to the user-set EndDate (capped at 1, so at least 1 month)
        public bool HasDeadline   { get; } = endDate.HasValue && endDate.Value > today;
        public int  DeadlineMonths { get; } = endDate.HasValue && endDate.Value > today
            ? Math.Max(1, (int)Math.Ceiling((endDate.Value - today).TotalDays / 30.44))
            : 0;
    }
}
