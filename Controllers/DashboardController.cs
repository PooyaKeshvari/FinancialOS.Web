using FinancialOS.Web.Repositories;
using FinancialOS.Web.Services;
using FinancialOS.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace FinancialOS.Web.Controllers;

public class DashboardController(
    IDashboardService dashboardService,
    IFinanceProfileRepository profileRepository,
    IDebtRepository debtRepository,
    IInvestmentRepository investmentRepository,
    IEmergencyFundService emergencyFundService,
    IRiskEngineService riskEngineService,
    ICashflowService cashflowService,
    IAdvisorService advisorService,
    IDebtStrategyService debtStrategyService) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var snapshot = await dashboardService.GetSnapshotAsync(cancellationToken);

        var profile = await profileRepository.GetAsync(cancellationToken);
        var debts = await debtRepository.GetAllAsync(cancellationToken);
        var investments = await investmentRepository.GetAllAsync(cancellationToken);

        var emergency = emergencyFundService.Analyze(profile, investments);
        var risk = riskEngineService.CalculateRisk(profile, debts, investments);
        var cashflow = cashflowService.BuildPlan(profile);
        var recommendations = advisorService.BuildRecommendations(profile, debts, investments, emergency, risk, cashflow);

        var avalanche = debtStrategyService.BuildStrategy(debts, DebtStrategyType.Avalanche);
        DateTime? freedomDate = avalanche.TotalMonths.HasValue
            ? DateTime.Today.AddMonths(avalanche.TotalMonths.Value)
            : null;

        return View(new DashboardViewModel
        {
            Snapshot = snapshot,
            TopRecommendations = recommendations.Take(3).ToList(),
            DebtFreedomDate = freedomDate,
            MonthsToDebtFreedom = avalanche.TotalMonths,
            TotalInterestRemaining = avalanche.TotalInterestPaid
        });
    }
}
