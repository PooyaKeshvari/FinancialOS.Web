using FinancialOS.Web.Services;

namespace FinancialOS.Web.ViewModels;

public class ForecastViewModel
{
    public int Months { get; set; }

    public required ForecastResult Forecast { get; set; }

    public string ChartDataJson { get; set; } = "[]";
}
