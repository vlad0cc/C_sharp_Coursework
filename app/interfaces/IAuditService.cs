using SimpleEDMS.model;

namespace SimpleEDMS.interfaces;

public interface IAuditService
{
    Task<IReadOnlyList<AuditLog>> GetAsync(
        Guid? workerId,
        Guid? documentId,
        DateTime? from,
        DateTime? to,
        CancellationToken cancellationToken = default);
}
