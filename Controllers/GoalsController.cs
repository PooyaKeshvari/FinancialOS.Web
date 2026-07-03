using FinancialOS.Web.Domain.Entities;
using FinancialOS.Web.Domain.Enums;
using FinancialOS.Web.Repositories;
using FinancialOS.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace FinancialOS.Web.Controllers;

public class GoalsController(
    IGoalRepository goalRepository,
    IGoalService goalService,
    IFinanceProfileRepository profileRepository,
    ICashflowService cashflowService) : Controller
{
    public async Task<IActionResult> Index(CancellationToken cancellationToken)
    {
        var profile = await profileRepository.GetAsync(cancellationToken);
        var cashflow = cashflowService.BuildPlan(profile);
        var goals = await goalRepository.GetAllAsync(cancellationToken);
        var projections = goalService.ProjectAll(goals, cashflow.Buffer > 0 ? cashflow.Buffer : 0m);

        ViewBag.Categories = Enum.GetValues<GoalCategory>();
        ViewBag.Buffer = cashflow.Buffer;
        return View(projections);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(Goal goal, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return RedirectToAction(nameof(Index));

        await goalRepository.AddAsync(goal, cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(Goal goal, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
            return RedirectToAction(nameof(Index));

        await goalRepository.UpdateAsync(goal, cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> MarkAchieved(int id, CancellationToken cancellationToken)
    {
        var goals = await goalRepository.GetAllAsync(cancellationToken);
        var goal = goals.FirstOrDefault(g => g.Id == id);
        if (goal is not null)
        {
            goal.IsAchieved = true;
            goal.CurrentAmount = goal.TargetAmount;
            await goalRepository.UpdateAsync(goal, cancellationToken);
        }
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        await goalRepository.DeleteAsync(id, cancellationToken);
        return RedirectToAction(nameof(Index));
    }
}
