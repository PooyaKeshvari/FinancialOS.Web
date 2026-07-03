using FinancialOS.Web.Repositories;
using FinancialOS.Web.Services;
using FinancialOS.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace FinancialOS.Web.Controllers;

public class CashflowController(
    IFinanceProfileRepository profileRepository,
    IInvestmentRepository investmentRepository,
    IExpenseRepository expenseRepository,
    ICashflowService cashflowService,
    IEmergencyFundService emergencyFundService,
    IOpportunityCostService opportunityCostService) : Controller
{
    public async Task<IActionResult> Index(int years = 10, CancellationToken cancellationToken = default)
    {
        var profile = await profileRepository.GetAsync(cancellationToken);
        var investments = await investmentRepository.GetAllAsync(cancellationToken);
        var expenses = await expenseRepository.GetAllAsync(cancellationToken);

        var vm = new CashflowViewModel
        {
            Profile = profile,
            Plan = cashflowService.BuildPlan(profile),
            EmergencyFund = emergencyFundService.Analyze(profile, investments),
            OpportunityCosts = opportunityCostService.Calculate(expenses, years)
        };

        return View(vm);
    }
}
