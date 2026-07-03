using FinancialOS.Web.Domain.Entities;

namespace FinancialOS.Web.Services;

public record ChatResponse(string Answer, string? DetailedInsight, string? Action);

public interface IChatService
{
    ChatResponse Answer(
        string question,
        FinanceProfile profile,
        IReadOnlyList<Debt> debts,
        IReadOnlyList<Investment> investments,
        IReadOnlyList<Goal> goals,
        EmergencyFundResult emergencyFund,
        RiskReport riskReport,
        CashflowPlan cashflowPlan);
}
