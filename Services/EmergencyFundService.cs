using FinancialOS.Web.Domain.Entities;
using FinancialOS.Web.Domain.Enums;

namespace FinancialOS.Web.Services;

public class EmergencyFundService : IEmergencyFundService
{
    public EmergencyFundResult Analyze(FinanceProfile profile, IReadOnlyList<Investment> investments)
    {
        var burnRate = profile.MonthlyExpenses;
        var liquidReserve = investments
            .Where(i => i.AssetType is InvestmentAssetType.CashReserve or InvestmentAssetType.Bonds or InvestmentAssetType.Gold)
            .Sum(i => i.AmountInvested + i.RealizedProfitLoss);

        var months = burnRate == 0 ? 0 : decimal.Round(liquidReserve / burnRate, 2, MidpointRounding.AwayFromZero);
        var risk = months switch
        {
            < 2m => "Critical",
            < 4m => "High",
            < 6m => "Moderate",
            _ => "Healthy"
        };

        return new EmergencyFundResult(burnRate, liquidReserve, months, risk);
    }
}
