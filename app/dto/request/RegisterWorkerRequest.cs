using SimpleEDMS.model;

namespace SimpleEDMS.dto.request;

public record RegisterWorkerRequest
{
    public string FullName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public WorkerPosition Position { get; init; }
    public string Department { get; init; } = string.Empty;
    public Guid? ManagerId { get; init; }
}
