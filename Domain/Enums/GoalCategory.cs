using System.ComponentModel.DataAnnotations;

namespace FinancialOS.Web.Domain.Enums;

public enum GoalCategory
{
    [Display(Name = "صندوق اضطراری")] EmergencyFund = 1,
    [Display(Name = "خودرو")] Vehicle,
    [Display(Name = "ملک / مسکن")] Property,
    [Display(Name = "سفر")] Travel,
    [Display(Name = "تحصیل")] Education,
    [Display(Name = "بازنشستگی")] Retirement,
    [Display(Name = "کسب‌وکار")] Business,
    [Display(Name = "سرمایه‌گذاری")] Investment,
    [Display(Name = "سایر")] Other
}
