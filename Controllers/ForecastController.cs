using System.Text.Json;
using FinancialOS.Web.Repositories;
using FinancialOS.Web.Services;
using FinancialOS.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace FinancialOS.Web.Controllers;

public class ForecastController(
    IFinanceProfileRepository profileRepository,
    IDebtRepository debtRepository,
    IInvestmentRepository investmentRepository,
    IForecastService forecastService) : Controller
{
    public async Task<IActionResult> Index(int months = 24, CancellationToken cancellationToken = default)
    {
        var profile = await profileRepository.GetAsync(cancellationToken);
        var debts = await debtRepository.GetAllAsync(cancellationToken);
        var investments = await investmentRepository.GetAllAsync(cancellationToken);

        var forecast = forecastService.BuildForecast(profile, debts, investments, months);
        var chartData = forecast.Timeline.Select(p => new { p.Month, p.NetWorth, p.Liabilities, p.Assets });

        return View(new ForecastViewModel
        {
            Months = forecast.Months,
            Forecast = forecast,
            ChartDataJson = JsonSerializer.Serialize(chartData)
        });
    }
}
