using FinancialOS.Web.Domain.Entities;
using FinancialOS.Web.Repositories;
using FinancialOS.Web.Services;
using FinancialOS.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace FinancialOS.Web.Controllers;

public class DebtsController(IDebtRepository debtRepository, IDebtStrategyService debtStrategyService) : Controller
{
    public async Task<IActionResult> Index(decimal extraMonthlyPayment = 0m, CancellationToken cancellationToken = default)
    {
        var debts = await debtRepository.GetAllAsync(cancellationToken);

        // Only auto-compute EndDate for debts where user hasn't set a deadline
        foreach (var debt in debts.Where(d => !d.EndDate.HasValue))
        {
            var months = debtStrategyService.CalculatePayoffMonths(debt.TotalAmount, debt.InterestRate, debt.MonthlyPayment, debt.PaymentFrequencyDays);
            debt.EndDate = months.HasValue ? debt.StartDate.AddMonths(months.Value) : null;
        }

        var vm = new DebtsPageViewModel
        {
            Debts = debts,
            Avalanche = debtStrategyService.BuildStrategy(debts, DebtStrategyType.Avalanche, extraMonthlyPayment),
            Snowball = debtStrategyService.BuildStrategy(debts, DebtStrategyType.Snowball, extraMonthlyPayment),
            NewDebt = new Debt { StartDate = DateTime.Today, PaymentFrequencyDays = 30 },
            ExtraMonthlyPayment = extraMonthlyPayment
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Debt debt, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return RedirectToAction(nameof(Index));

        if (!debt.EndDate.HasValue)
        {
            var months = debtStrategyService.CalculatePayoffMonths(debt.TotalAmount, debt.InterestRate, debt.MonthlyPayment, debt.PaymentFrequencyDays);
            debt.EndDate = months.HasValue ? debt.StartDate.AddMonths(months.Value) : null;
        }

        await debtRepository.AddAsync(debt, cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Debt debt, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return RedirectToAction(nameof(Index));

        if (!debt.EndDate.HasValue)
        {
            var months = debtStrategyService.CalculatePayoffMonths(debt.TotalAmount, debt.InterestRate, debt.MonthlyPayment, debt.PaymentFrequencyDays);
            debt.EndDate = months.HasValue ? debt.StartDate.AddMonths(months.Value) : null;
        }

        await debtRepository.UpdateAsync(debt, cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await debtRepository.DeleteAsync(id, cancellationToken);
        return RedirectToAction(nameof(Index));
    }
}
