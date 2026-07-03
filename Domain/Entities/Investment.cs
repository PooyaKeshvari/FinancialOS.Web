using FinancialOS.Web.Domain.Enums;

namespace FinancialOS.Web.Domain.Entities;

public class Investment
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public InvestmentAssetType AssetType { get; set; }

    public decimal AmountInvested { get; set; }

    public decimal ExpectedReturn { get; set; }

    public decimal RealizedProfitLoss { get; set; }
}
