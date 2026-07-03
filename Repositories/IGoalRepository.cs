using FinancialOS.Web.Domain.Entities;

namespace FinancialOS.Web.Repositories;

public interface IGoalRepository
{
    Task<List<Goal>> GetAllAsync(CancellationToken cancellationToken = default);

    Task AddAsync(Goal goal, CancellationToken cancellationToken = default);

    Task UpdateAsync(Goal goal, CancellationToken cancellationToken = default);

    Task DeleteAsync(int id, CancellationToken cancellationToken = default);
}
