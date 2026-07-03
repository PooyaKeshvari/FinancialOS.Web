using FinancialOS.Web.Repositories;
using FinancialOS.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace FinancialOS.Web.Controllers.Api;

[ApiController]
[Route("api/finance")]
public class FinanceApiController(
    IFinanceProfileRepository profileRepository,
    IDebtRepository debtRepository,
    IInvestmentRepository investmentRepository,
    IDashboardService dashboardService,
    IForecastService forecastService,
    IScenarioService scenarioService,
    IEmergencyFundService emergencyFundService,
    IRiskEngineService riskEngineService,
    ICashflowService cashflowService,
    IAdvisorService advisorService) : ControllerBase
{
    [HttpGet("summary")]
    public async Task<IActionResult> Summary(CancellationToken cancellationToken)
    {
        var snapshot = await dashboardService.GetSnapshotAsync(cancellationToken);
        return Ok(snapshot);
    }

    [HttpGet("forecast")]
    public async Task<IActionResult> Forecast([FromQuery] int months = 24, CancellationToken cancellationToken = default)
    {
        var profile = await profileRepository.GetAsync(cancellationToken);
        var debts = await debtRepository.GetAllAsync(cancellationToken);
        var investments = await investmentRepository.GetAllAsync(cancellationToken);

        return Ok(forecastService.BuildForecast(profile, debts, investments, months));
    }

    [HttpPost("scenario")]
    public async Task<IActionResult> Scenario([FromBody] ScenarioInput input, CancellationToken cancellationToken)
    {
        var profile = await profileRepository.GetAsync(cancellationToken);
        var debts = await debtRepository.GetAllAsync(cancellationToken);
        var investments = await investmentRepository.GetAllAsync(cancellationToken);

        return Ok(scenarioService.Simulate(profile, debts, investments, input));
    }

    [HttpGet("advisor")]
    public async Task<IActionResult> Advisor(CancellationToken cancellationToken)
    {
        var profile = await profileRepository.GetAsync(cancellationToken);
        var debts = await debtRepository.GetAllAsync(cancellationToken);
        var investments = await investmentRepository.GetAllAsync(cancellationToken);
        var emergency = emergencyFundService.Analyze(profile, investments);
        var risk = riskEngineService.CalculateRisk(profile, debts, investments);
        var cashflow = cashflowService.BuildPlan(profile);

        return Ok(advisorService.BuildRecommendations(profile, debts, investments, emergency, risk, cashflow));
    }
}
