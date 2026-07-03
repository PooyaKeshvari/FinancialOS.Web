using FinancialOS.Web.Domain.Entities;

namespace FinancialOS.Web.Repositories;

public interface IExpenseRepository
{
    Task<List<ExpenseItem>> GetAllAsync(CancellationToken cancellationToken = default);
}
