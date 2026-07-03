using FinancialOS.Web.Services;

namespace FinancialOS.Web.ViewModels;

public class AdvisorViewModel
{
    public required RiskReport Risk { get; set; }

    public required EmergencyFundResult EmergencyFund { get; set; }

    public required IReadOnlyList<AdvisorRecommendation> Recommendations { get; set; }
}
