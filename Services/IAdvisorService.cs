using FinancialOS.Web.Domain.Entities;

namespace FinancialOS.Web.Services;

public interface IAdvisorService
{
    IReadOnlyList<AdvisorRecommendation> BuildRecommendations(
        FinanceProfile profile,
        IReadOnlyList<Debt> debts,
        IReadOnlyList<Investment> investments,
        EmergencyFundResult emergencyFund,
        RiskReport riskReport,
        CashflowPlan cashflowPlan);
}
