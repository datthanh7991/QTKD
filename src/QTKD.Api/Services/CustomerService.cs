using QTKD.Api.DTOs;
using QTKD.Api.Repositories;
namespace QTKD.Api.Services;
public class CustomerService(ICustomerRepository repository) : ICustomerService
{
    public async Task<List<CustomerDto>> GetAllAsync(CancellationToken ct)
    {
        var customers = await repository.GetAllAsync(ct);
        return customers.Select(c => new CustomerDto(c.Id, c.Name, c.Status)).ToList();
    }
}
