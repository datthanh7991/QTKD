using Microsoft.EntityFrameworkCore;
using QTKD.Api.Data;
using QTKD.Api.Models;

namespace QTKD.Api.Repositories;
public class CustomerRepository(QtkdDbContext db) : ICustomerRepository
{
    public Task<List<Customer>> GetAllAsync(CancellationToken ct) =>
        db.Customers.AsNoTracking().OrderBy(c => c.Id).ToListAsync(ct);
}
