using FinancialOS.Web.Data;
using FinancialOS.Web.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinancialOS.Web.Repositories;

public class GoalRepository(FinancialOsDbContext db) : IGoalRepository
{
    public Task<List<Goal>> GetAllAsync(CancellationToken cancellationToken = default)
        => db.Goals.OrderBy(g => g.IsAchieved).ThenBy(g => g.TargetDate).ToListAsync(cancellationToken);

    public async Task AddAsync(Goal goal, CancellationToken cancellationToken = default)
    {
        db.Goals.Add(goal);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Goal goal, CancellationToken cancellationToken = default)
    {
        db.Goals.Update(goal);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var goal = await db.Goals.FindAsync([id], cancellationToken);
        if (goal is not null)
        {
            db.Goals.Remove(goal);
            await db.SaveChangesAsync(cancellationToken);
        }
    }
}
