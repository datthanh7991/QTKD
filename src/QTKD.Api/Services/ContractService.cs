using QTKD.Api.DTOs;
using QTKD.Api.Repositories;
namespace QTKD.Api.Services;
public class ContractService(IContractRepository repository) : IContractService
{
    public async Task<ContractDto?> GetByIdAsync(int id, CancellationToken ct)
    {
        var contract = await repository.GetByIdAsync(id, ct);
        if (contract == null) return null;
        return new ContractDto(contract.Id, contract.ContractNo, contract.CustomerId,
            contract.Customer.Name, contract.StartDate, contract.EndDate, contract.Status);
    }
}
