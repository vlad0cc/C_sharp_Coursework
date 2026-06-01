using SimpleEDMS.model;

namespace SimpleEDMS.dto.response;

public record WorkerResponse
{
    public Guid Id { get; init; }
    public string FullName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public WorkerPosition Position { get; init; }
    public string Department { get; init; } = string.Empty;
    public Guid? ManagerId { get; init; }
    public DateTime CreatedAt { get; init; }
    public bool IsActive { get; init; }
}
