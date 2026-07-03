using FinancialOS.Web.Domain.Entities;

namespace FinancialOS.Web.Services;

public interface IScenarioService
{
    ScenarioComparison Simulate(
        FinanceProfile profile,
        IReadOnlyList<Debt> debts,
        IReadOnlyList<Investment> investments,
        ScenarioInput input);
}
