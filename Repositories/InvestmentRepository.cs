using FinancialOS.Web.Data;
using FinancialOS.Web.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinancialOS.Web.Repositories;

public class InvestmentRepository(FinancialOsDbContext db) : IInvestmentRepository
{
    public Task<List<Investment>> GetAllAsync(CancellationToken cancellationToken = default)
        => db.Investments.OrderBy(i => i.AssetType).ToListAsync(cancellationToken);

    public async Task AddAsync(Investment investment, CancellationToken cancellationToken = default)
    {
        db.Investments.Add(investment);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Investment investment, CancellationToken cancellationToken = default)
    {
        var existing = await db.Investments.FindAsync([investment.Id], cancellationToken);
        if (existing is null) return;
        existing.Name = investment.Name;
        existing.AssetType = investment.AssetType;
        existing.AmountInvested = investment.AmountInvested;
        existing.ExpectedReturn = investment.ExpectedReturn;
        existing.RealizedProfitLoss = investment.RealizedProfitLoss;
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var investment = await db.Investments.FindAsync([id], cancellationToken);
        if (investment is not null)
        {
            db.Investments.Remove(investment);
            await db.SaveChangesAsync(cancellationToken);
        }
    }
}
