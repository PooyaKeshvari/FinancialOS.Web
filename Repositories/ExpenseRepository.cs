using FinancialOS.Web.Data;
using FinancialOS.Web.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FinancialOS.Web.Repositories;

public class ExpenseRepository(FinancialOsDbContext db) : IExpenseRepository
{
    public Task<List<ExpenseItem>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        return db.ExpenseItems.OrderByDescending(e => e.ExpenseDate).ToListAsync(cancellationToken);
    }
}
