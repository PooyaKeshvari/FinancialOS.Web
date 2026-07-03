using FinancialOS.Web.Domain.Entities;

namespace FinancialOS.Web.Services;

public interface IForecastService
{
    ForecastResult BuildForecast(FinanceProfile profile, IReadOnlyList<Debt> debts, IReadOnlyList<Investment> investments, int months);
}
