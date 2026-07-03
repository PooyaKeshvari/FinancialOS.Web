using FinancialOS.Web.Repositories;

namespace FinancialOS.Web.Services;

public class DashboardService(
    IFinanceProfileRepository profileRepository,
    IDebtRepository debtRepository,
    IInvestmentRepository investmentRepository,
    ICashflowService cashflowService,
    IRiskEngineService riskEngineService,
    IEmergencyFundService emergencyFundService) : IDashboardService
{
    public async Task<DashboardSnapshot> GetSnapshotAsync(CancellationToken cancellationToken = default)
    {
        var profile = await profileRepository.GetAsync(cancellationToken);
        var debts = await debtRepository.GetAllAsync(cancellationToken);
        var investments = await investmentRepository.GetAllAsync(cancellationToken);

        var totalAssets = investments.Sum(i => i.AmountInvested + i.RealizedProfitLoss);
        var totalLiabilities = debts.Sum(d => d.TotalAmount);
        var netWorth = totalAssets - totalLiabilities;
        var monthlyCashflow = profile.MonthlyIncome - profile.MonthlyExpenses - debts.Sum(d => d.MonthlyPayment);

        var cashflow = cashflowService.BuildPlan(profile);
        var emergencyFund = emergencyFundService.Analyze(profile, investments);
        var risk = riskEngineService.CalculateRisk(profile, debts, investments);

        return new DashboardSnapshot(
            decimal.Round(totalAssets, 2, MidpointRounding.AwayFromZero),
            decimal.Round(totalLiabilities, 2, MidpointRounding.AwayFromZero),
            decimal.Round(netWorth, 2, MidpointRounding.AwayFromZero),
            decimal.Round(monthlyCashflow, 2, MidpointRounding.AwayFromZero),
            cashflow,
            risk,
            emergencyFund);
    }
}
