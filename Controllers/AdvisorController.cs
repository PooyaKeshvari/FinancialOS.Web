using FinancialOS.Web.Repositories;
using FinancialOS.Web.Services;
using FinancialOS.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace FinancialOS.Web.Controllers;

public class AdvisorController(
    IFinanceProfileRepository profileRepository,
    IDebtRepository debtRepository,
    IInvestmentRepository investmentRepository,
    IEmergencyFundService emergencyFundService,
    IRiskEngineService riskEngineService,
    ICashflowService cashflowService,
    IAdvisorService advisorService) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var profile = await profileRepository.GetAsync(cancellationToken);
        var debts = await debtRepository.GetAllAsync(cancellationToken);
        var investments = await investmentRepository.GetAllAsync(cancellationToken);

        var emergency = emergencyFundService.Analyze(profile, investments);
        var risk = riskEngineService.CalculateRisk(profile, debts, investments);
        var cashflow = cashflowService.BuildPlan(profile);

        return View(new AdvisorViewModel
        {
            Risk = risk,
            EmergencyFund = emergency,
            Recommendations = advisorService.BuildRecommendations(profile, debts, investments, emergency, risk, cashflow)
        });
    }
}
