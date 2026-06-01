using SimpleEDMS.dto.request;
using SimpleEDMS.model;

namespace SimpleEDMS.interfaces;

public interface IAuthService
{
    Task<Worker> RegisterAsync(RegisterWorkerRequest request, CancellationToken cancellationToken = default);
    Task<(Worker Worker, AuthToken Token)> LoginAsync(LoginRequest request, CancellationToken cancellationToken = default);
}
