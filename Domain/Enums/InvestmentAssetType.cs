using System.ComponentModel.DataAnnotations;

namespace FinancialOS.Web.Domain.Enums;

public enum InvestmentAssetType
{
    [Display(Name = "سهام")] Stocks = 1,
    [Display(Name = "ارز دیجیتال")] Crypto = 2,
    [Display(Name = "طلا")] Gold = 3,
    [Display(Name = "اوراق / سپرده")] Bonds = 4,
    [Display(Name = "کسب‌وکار")] Business = 5,
    [Display(Name = "ذخیره نقدی")] CashReserve = 6,
    [Display(Name = "ملک / مسکن")] RealEstate = 7
}
