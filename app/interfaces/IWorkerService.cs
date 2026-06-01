using SimpleEDMS.model;

namespace SimpleEDMS.interfaces;

public interface IWorkerService
{
    Task<IReadOnlyList<Worker>> GetAllAsync(CancellationToken cancellationToken = default);
    Task<Worker?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IReadOnlyList<Worker>> GetChainAsync(Guid workerId, CancellationToken cancellationToken = default);
}
