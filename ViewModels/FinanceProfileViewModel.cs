using FinancialOS.Web.Domain.Entities;

namespace FinancialOS.Web.ViewModels;

public class FinanceProfileViewModel
{
    public required FinanceProfile Profile { get; set; }

    public bool Updated { get; set; }
}
