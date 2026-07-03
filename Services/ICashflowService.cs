using FinancialOS.Web.Domain.Entities;

namespace FinancialOS.Web.Services;

public interface ICashflowService
{
    CashflowPlan BuildPlan(FinanceProfile profile);
}
