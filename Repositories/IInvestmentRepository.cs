using FinancialOS.Web.Domain.Entities;

namespace FinancialOS.Web.Repositories;

public interface IInvestmentRepository
{
    Task<List<Investment>> GetAllAsync(CancellationToken cancellationToken = default);

    Task AddAsync(Investment investment, CancellationToken cancellationToken = default);

    Task UpdateAsync(Investment investment, CancellationToken cancellationToken = default);

    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
