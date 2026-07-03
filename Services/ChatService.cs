using FinancialOS.Web.Domain.Entities;

namespace FinancialOS.Web.Services;

public class ChatService(IDebtStrategyService debtStrategyService) : IChatService
{
    public ChatResponse Answer(
        string question,
        FinanceProfile profile,
        IReadOnlyList<Debt> debts,
        IReadOnlyList<Investment> investments,
        IReadOnlyList<Goal> goals,
        EmergencyFundResult emergencyFund,
        RiskReport riskReport,
        CashflowPlan cashflowPlan)
    {
        var q = question.ToLowerInvariant();

        // Total debt
        if (Contains(q, "how much debt", "total debt", "owe", "liabilities", "loan total",
                     "بدهی", "قرض", "وام", "مجموع بدهی", "چقدر بدهی", "کل بدهی"))
        {
            var total = debts.Sum(d => d.TotalAmount);
            var highestRate = debts.OrderByDescending(d => d.InterestRate).FirstOrDefault();
            return new ChatResponse(
                $"شما {debts.Count} بدهی فعال دارید که جمعاً {total:N0} تومان می‌شود.",
                highestRate is not null
                    ? $"گران‌ترین بدهی شما «{highestRate.Name}» با نرخ بهره سالانه {highestRate.InterestRate:F1}٪ است. جمع اقساط ماهانه: {debts.Sum(d => d.MonthlyPayment):N0} تومان."
                    : null,
                debts.Count > 0 ? "برای شبیه‌سازی روش‌های آوالانچ و گلوله‌برفی به صفحه بدهی‌ها بروید." : null);
        }

        // Which debt first
        if (Contains(q, "which debt", "pay first", "pay off first", "start with",
                     "کدام بدهی", "اول پرداخت", "اولویت بدهی", "کدام را اول"))
        {
            var avalanche = debtStrategyService.BuildStrategy(debts, DebtStrategyType.Avalanche);
            var snowball = debtStrategyService.BuildStrategy(debts, DebtStrategyType.Snowball);
            var avFirst = avalanche.Lines.FirstOrDefault()?.DebtName ?? "ندارد";
            var sbFirst = snowball.Lines.FirstOrDefault()?.DebtName ?? "ندارد";
            return new ChatResponse(
                $"روش آوالانچ (کمترین سود): اول «{avFirst}» را پرداخت کنید. روش گلوله‌برفی (سریع‌ترین پیروزی): اول «{sbFirst}».",
                $"آوالانچ {avalanche.TotalInterestPaid:N0} تومان سود در {avalanche.TotalMonths} ماه. گلوله‌برفی {snowball.TotalMonths} ماه طول می‌کشد و {snowball.TotalInterestPaid - avalanche.TotalInterestPaid:N0} تومان سود بیشتر پرداخت می‌کنید.",
                "اگر می‌خواهید سود کمتری بدهید → آوالانچ. اگر انگیزه می‌خواهید → گلوله‌برفی.");
        }

        // Debt-free date
        if (Contains(q, "debt free", "debt-free", "free of debt", "pay off all", "when finish", "when done", "payoff date",
                     "بدهی‌فری", "آزادی از بدهی", "پایان بدهی", "چه زمانی بدهی", "کی تموم", "کی تمام"))
        {
            var strategy = debtStrategyService.BuildStrategy(debts, DebtStrategyType.Avalanche);
            if (strategy.TotalMonths.HasValue)
            {
                var date = DateTime.Today.AddMonths(strategy.TotalMonths.Value);
                return new ChatResponse(
                    $"تاریخ آزادی از بدهی: {date:MMMM yyyy} — {strategy.TotalMonths.Value} ماه دیگر.",
                    $"جمع سودی که پرداخت می‌کنید: {strategy.TotalInterestPaid:N0} تومان. پرداخت اضافی ماهانه حتی مقدار کم هم این تاریخ را جلو می‌اندازد.",
                    "در صفحه بدهی‌ها مبلغ پرداخت اضافی وارد کنید تا ببینید چقدر زودتر آزاد می‌شوید.");
            }
            return new ChatResponse(
                "با نرخ پرداخت فعلی، برخی بدهی‌ها قابل بازپرداخت نیستند (قسط ≤ سود ماهانه).",
                "قسط ماهانه باید از سود ماهانه بیشتر باشد تا مانده کاهش پیدا کند.",
                "در صفحه بدهی‌ها مبلغ قسط را افزایش دهید.");
        }

        // Emergency fund
        if (Contains(q, "emergency", "emergency fund", "safety net", "cash reserve",
                     "اضطراری", "صندوق اضطراری", "ذخیره", "دوام", "منابع نقدی"))
        {
            return new ChatResponse(
                $"صندوق اضطراری: {emergencyFund.MonthsOfSurvival:F1} ماه دوام. وضعیت: {emergencyFund.RiskLevel}",
                $"{emergencyFund.LiquidReserve:N0} تومان ذخیره نقدی (نقد، طلا، اوراق) در برابر {emergencyFund.MonthlyBurnRate:N0} تومان هزینه ماهانه. هدف ۶ ماه = {emergencyFund.MonthlyBurnRate * 6:N0} تومان.",
                emergencyFund.MonthsOfSurvival < 3
                    ? "اولویت: ۲۰٪ سرمایه‌گذاری را به صندوق اضطراری منتقل کنید."
                    : "خوب است — تا رسیدن به ۶ ماه ادامه دهید.");
        }

        // Investments
        if (Contains(q, "investment", "portfolio", "stock", "crypto", "gold", "return",
                     "سرمایه‌گذاری", "پورتفولیو", "سهام", "طلا", "ارز دیجیتال", "بازده"))
        {
            var total = investments.Sum(i => i.AmountInvested);
            var pnl = investments.Sum(i => i.RealizedProfitLoss);
            var avgReturn = investments.Count > 0 ? investments.Average(i => i.ExpectedReturn) * 100m : 0m;
            var types = investments.Select(i => i.AssetType.ToString()).Distinct().Count();
            return new ChatResponse(
                $"پورتفولیو: {total:N0} تومان سرمایه‌گذاری در {types} نوع دارایی. سود/زیان محقق‌شده: {pnl:N0} تومان.",
                $"میانگین بازده سالانه مورد انتظار: {avgReturn:F1}٪. با این نرخ (قانون ۷۲)، پورتفولیوی شما در {(avgReturn > 0 ? (72m / avgReturn).ToString("F1") : "∞")} سال دو برابر می‌شود.",
                "حداقل ۳ نوع دارایی مختلف برای تنوع مناسب توصیه می‌شود. صفحه سرمایه‌گذاری را ببینید.");
        }

        // Score / health
        if (Contains(q, "score", "health", "stability", "how am i doing", "status",
                     "امتیاز", "ثبات", "وضعیت مالی", "حال مالی", "سلامت مالی"))
        {
            var tier = riskReport.FinancialStabilityScore >= 80 ? "انعطاف‌پذیر" :
                       riskReport.FinancialStabilityScore >= 60 ? "باثبات" :
                       riskReport.FinancialStabilityScore >= 40 ? "آسیب‌پذیر" : "بحرانی";
            return new ChatResponse(
                $"امتیاز ثبات مالی: {riskReport.FinancialStabilityScore}/۱۰۰ — {tier}",
                $"نسبت ریسک بدهی: {riskReport.DebtRiskRatio:F2}. شاخص ثبات درآمد: {riskReport.IncomeStabilityIndex}/۱۰۰. {riskReport.Summary}",
                "برای تحلیل کامل عوامل موثر به صفحه مشاور هوشمند بروید.");
        }

        // Cashflow / savings buffer
        if (Contains(q, "save monthly", "monthly savings", "cashflow", "surplus", "buffer", "leftover",
                     "پس‌انداز", "جریان نقدی", "باقیمانده", "مازاد", "بودجه"))
        {
            return new ChatResponse(
                $"باقیمانده ماهانه پس از هزینه‌ها، بدهی و سرمایه‌گذاری: {cashflowPlan.Buffer:N0} تومان",
                $"نیاز: {cashflowPlan.Needs:N0} | بدهی: {cashflowPlan.DebtRepayment:N0} | سرمایه: {cashflowPlan.Investments:N0} | سبک‌زندگی: {cashflowPlan.Lifestyle:N0} | باقی: {cashflowPlan.Buffer:N0}",
                cashflowPlan.Buffer < 0
                    ? "بودجه منفی است — هزینه‌های اختیاری را فوراً کاهش دهید."
                    : "مازاد را ابتدا به صندوق اضطراری یا پرداخت اضافی بدهی اختصاص دهید.");
        }

        // Goals
        if (Contains(q, "goal", "target", "objective", "reach", "achieve",
                     "هدف", "اهداف", "برنامه", "رسیدن به"))
        {
            var activeGoals = goals.Where(g => !g.IsAchieved).ToList();
            return new ChatResponse(
                $"شما {activeGoals.Count} هدف مالی فعال دارید.",
                activeGoals.Count > 0
                    ? string.Join(" | ", activeGoals.Take(3).Select(g => $"{g.Name}: {g.CurrentAmount:N0} / {g.TargetAmount:N0}"))
                    : "هیچ هدف فعالی تعریف نشده است.",
                "به صفحه اهداف بروید تا پیشرفت و برنامه زمانی هوشمند را ببینید.");
        }

        // Income
        if (Contains(q, "income", "earn", "salary", "revenue",
                     "درآمد", "حقوق", "ماهانه چقدر", "دستمزد"))
        {
            return new ChatResponse(
                $"درآمد ماهانه ثبت‌شده: {profile.MonthlyIncome:N0} تومان",
                $"پس از هزینه‌های ثابت ({profile.MonthlyExpenses:N0})، درآمد قابل تصرف {profile.MonthlyIncome - profile.MonthlyExpenses:N0} تومان است. پروفایل ریسک: {profile.RiskProfile}",
                "در صفحه پروفایل می‌توانید درآمد را به‌روز کنید — تمام محاسبات بر اساس این عدد هستند.");
        }

        // Net worth
        if (Contains(q, "net worth", "how rich", "total assets", "wealth",
                     "ارزش خالص", "ثروت", "جمع دارایی", "ثروت خالص"))
        {
            var assets = investments.Sum(i => i.AmountInvested + i.RealizedProfitLoss);
            var liabilities = debts.Sum(d => d.TotalAmount);
            var nw = assets - liabilities;
            return new ChatResponse(
                $"ارزش خالص: {nw:N0} تومان (دارایی {assets:N0} − بدهی {liabilities:N0})",
                nw < 0
                    ? "ارزش خالص منفی است — بدهی بیشتر از دارایی دارید. اولویت را کاهش بدهی قرار دهید."
                    : "ارزش خالص مثبت است. برای پیش‌بینی ۵ ساله صفحه پیش‌بینی را ببینید.",
                "صفحه پیش‌بینی نمودار رشد ارزش خالص را نشان می‌دهد.");
        }

        // Fallback
        return new ChatResponse(
            "متوجه سوال نشدم. می‌توانم در این موارد کمک کنم:",
            "• مجموع بدهی‌هایم چقدر است؟ • کدام بدهی را اول پرداخت کنم؟ • چه زمانی بدهی‌فری می‌شوم؟ • صندوق اضطراری‌ام کافی است؟ • امتیاز مالی‌ام چقدر است؟ • ماهانه چقدر می‌توانم پس‌انداز کنم؟ • ارزش خالص دارایی‌هایم چقدر است؟",
            "سوال را تغییر دهید یا یکی از سوالات پیشنهادی را امتحان کنید.");
    }

    private static bool Contains(string input, params string[] keywords)
        => keywords.Any(k => input.Contains(k, StringComparison.OrdinalIgnoreCase));
}
