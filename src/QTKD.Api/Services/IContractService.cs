using QTKD.Api.DTOs;
namespace QTKD.Api.Services;
public interface IContractService
{
    Task<ContractDto?> GetByIdAsync(int id, CancellationToken ct);
}
