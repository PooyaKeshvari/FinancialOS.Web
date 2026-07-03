using FinancialOS.Web.Domain.Entities;
using FinancialOS.Web.Repositories;
using FinancialOS.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace FinancialOS.Web.Controllers;

public class InvestmentsController(IInvestmentRepository investmentRepository) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var investments = await investmentRepository.GetAllAsync(cancellationToken);
        var vm = new InvestmentsPageViewModel
        {
            Investments = investments,
            NewInvestment = new Investment(),
            TotalInvested = investments.Sum(i => i.AmountInvested),
            TotalRealizedPnL = investments.Sum(i => i.RealizedProfitLoss)
        };

        return View(vm);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Investment investment, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return RedirectToAction(nameof(Index));

        await investmentRepository.AddAsync(investment, cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Investment investment, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return RedirectToAction(nameof(Index));

        await investmentRepository.UpdateAsync(investment, cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await investmentRepository.DeleteAsync(id, cancellationToken);
        return RedirectToAction(nameof(Index));
    }
}
