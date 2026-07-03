using FinancialOS.Web.Repositories;
using FinancialOS.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace FinancialOS.Web.Controllers;

public class FinanceProfileController(IFinanceProfileRepository profileRepository) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index(bool updated = false, CancellationToken cancellationToken = default)
    {
        var profile = await profileRepository.GetAsync(cancellationToken);
        return View(new FinanceProfileViewModel
        {
            Profile = profile,
            Updated = updated
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Index(FinanceProfileViewModel vm, CancellationToken cancellationToken)
    {
        if (!ModelState.IsValid)
        {
            vm.Updated = false;
            return View(vm);
        }

        await profileRepository.UpdateAsync(vm.Profile, cancellationToken);
        return RedirectToAction(nameof(Index), new { updated = true });
    }
}
