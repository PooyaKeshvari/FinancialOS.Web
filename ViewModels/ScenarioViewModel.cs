using FinancialOS.Web.Services;

namespace FinancialOS.Web.ViewModels;

public class ScenarioViewModel
{
    public ScenarioInput Input { get; set; } = new(24, 500m, 0m, 100m);

    public ScenarioComparison? Result { get; set; }
}
