using FinancialOS.Web.Domain.Entities;

namespace FinancialOS.Web.Repositories;

public interface IDebtRepository
{
    Task<List<Debt>> GetAllAsync(CancellationToken cancellationToken = default);

    Task AddAsync(Debt debt, CancellationToken cancellationToken = default);

    Task UpdateAsync(Debt debt, CancellationToken cancellationToken = default);

    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
