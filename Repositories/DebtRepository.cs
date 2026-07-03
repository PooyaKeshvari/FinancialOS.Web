using FinancialOS.Web.Data;
using FinancialOS.Web.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinancialOS.Web.Repositories;

public class DebtRepository(FinancialOsDbContext db) : IDebtRepository
{
    public Task<List<Debt>> GetAllAsync(CancellationToken cancellationToken = default)
        => db.Debts.OrderBy(d => d.Name).ToListAsync(cancellationToken);

    public async Task AddAsync(Debt debt, CancellationToken cancellationToken = default)
    {
        db.Debts.Add(debt);
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Debt debt, CancellationToken cancellationToken = default)
    {
        var existing = await db.Debts.FindAsync([debt.Id], cancellationToken);
        if (existing is null) return;
        existing.Name = debt.Name;
        existing.TotalAmount = debt.TotalAmount;
        existing.InterestRate = debt.InterestRate;
        existing.MonthlyPayment = debt.MonthlyPayment;
        existing.StartDate = debt.StartDate;
        existing.EndDate = debt.EndDate;
        existing.PaymentFrequencyDays = debt.PaymentFrequencyDays;
        await db.SaveChangesAsync(cancellationToken);
    }

    public async Task DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var debt = await db.Debts.FindAsync([id], cancellationToken);
        if (debt is not null)
        {
            db.Debts.Remove(debt);
            await db.SaveChangesAsync(cancellationToken);
        }
    }
}
