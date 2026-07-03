using FinancialOS.Web.Domain.Entities;

namespace FinancialOS.Web.Services;

public interface IEmergencyFundService
{
    EmergencyFundResult Analyze(FinanceProfile profile, IReadOnlyList<Investment> investments);
}
