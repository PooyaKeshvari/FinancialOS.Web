using FinancialOS.Web.Repositories;
using FinancialOS.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace FinancialOS.Web.Controllers;

public class ChatController(
    IChatService chatService,
    IFinanceProfileRepository profileRepository,
    IDebtRepository debtRepository,
    IInvestmentRepository investmentRepository,
    IGoalRepository goalRepository,
    IEmergencyFundService emergencyFundService,
    IRiskEngineService riskEngineService,
    ICashflowService cashflowService) : Controller
{
    public IActionResult Index() => View();

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Ask([FromForm] string question, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(question))
            return Json(new { answer = "Please enter a question.", detail = (string?)null, action = (string?)null });

        var profile = await profileRepository.GetAsync(cancellationToken);
        var debts = await debtRepository.GetAllAsync(cancellationToken);
        var investments = await investmentRepository.GetAllAsync(cancellationToken);
        var goals = await goalRepository.GetAllAsync(cancellationToken);
        var emergency = emergencyFundService.Analyze(profile, investments);
        var risk = riskEngineService.CalculateRisk(profile, debts, investments);
        var cashflow = cashflowService.BuildPlan(profile);

        var response = chatService.Answer(question, profile, debts, investments, goals, emergency, risk, cashflow);

        return Json(new
        {
            answer = response.Answer,
            detail = response.DetailedInsight,
            action = response.Action
        });
    }
}
