using FinancialOS.Web.Domain.Entities;

namespace FinancialOS.Web.Services;

public interface IRiskEngineService
{
    RiskReport CalculateRisk(FinanceProfile profile, IReadOnlyList<Debt> debts, IReadOnlyList<Investment> investments);
}
