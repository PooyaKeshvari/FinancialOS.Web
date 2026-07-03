using FinancialOS.Web.Repositories;
using FinancialOS.Web.Services;
using FinancialOS.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace FinancialOS.Web.Controllers;

public class ScenarioController(
    IFinanceProfileRepository profileRepository,
    IDebtRepository debtRepository,
    IInvestmentRepository investmentRepository,
    IScenarioService scenarioService) : Controller
{
    [HttpGet]
    public IActionResult Index()
    {
        return View(new ScenarioViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(ScenarioViewModel vm, CancellationToken cancellationToken)
    {
        var profile = await profileRepository.GetAsync(cancellationToken);
        var debts = await debtRepository.GetAllAsync(cancellationToken);
        var investments = await investmentRepository.GetAllAsync(cancellationToken);

        vm.Result = scenarioService.Simulate(profile, debts, investments, vm.Input);
        return View(vm);
    }
}
