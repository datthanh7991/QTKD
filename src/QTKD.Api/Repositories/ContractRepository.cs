using Microsoft.EntityFrameworkCore;
using QTKD.Api.Data;
using QTKD.Api.Models;

namespace QTKD.Api.Repositories;
public class ContractRepository(QtkdDbContext db) : IContractRepository
{
    public Task<Contract?> GetByIdAsync(int id, CancellationToken ct) =>
        db.Contracts.AsNoTracking().Include(c => c.Customer).FirstOrDefaultAsync(c => c.Id == id, ct);
}
