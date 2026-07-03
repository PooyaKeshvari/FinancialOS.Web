using FinancialOS.Web.Domain.Entities;

namespace FinancialOS.Web.Repositories;

public interface IFinanceProfileRepository
{
    Task<FinanceProfile> GetAsync(CancellationToken cancellationToken = default);

    Task UpdateAsync(FinanceProfile profile, CancellationToken cancellationToken = default);
}
