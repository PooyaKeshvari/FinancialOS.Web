using System.ComponentModel.DataAnnotations;

namespace FinancialOS.Web.Domain.Enums;

public enum RiskProfile
{
    [Display(Name = "محتاط")] Low = 1,
    [Display(Name = "متعادل")] Medium = 2,
    [Display(Name = "تهاجمی")] High = 3
}
