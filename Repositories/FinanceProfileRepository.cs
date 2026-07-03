using FinancialOS.Web.Data;
using FinancialOS.Web.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinancialOS.Web.Repositories;

public class FinanceProfileRepository(FinancialOsDbContext db) : IFinanceProfileRepository
{
    public async Task<FinanceProfile> GetAsync(CancellationToken cancellationToken = default)
    {
        var profile = await db.FinanceProfiles.FirstOrDefaultAsync(cancellationToken);
        return profile ?? new FinanceProfile { MonthlyIncome = 0, MonthlyExpenses = 0 };
    }

    public async Task UpdateAsync(FinanceProfile profile, CancellationToken cancellationToken = default)
    {
        var existing = await db.FinanceProfiles.FirstOrDefaultAsync(cancellationToken);

        if (existing is null)
        {
            db.FinanceProfiles.Add(profile);
        }
        else
        {
            existing.MonthlyIncome = profile.MonthlyIncome;
            existing.MonthlyExpenses = profile.MonthlyExpenses;
            existing.RiskProfile = profile.RiskProfile;
            existing.IncomeStabilityIndex = profile.IncomeStabilityIndex;
        }

        await db.SaveChangesAsync(cancellationToken);
    }
}
