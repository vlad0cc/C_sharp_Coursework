using SimpleEDMS.model;

namespace SimpleEDMS.dto.response;

public record DocumentFlowResponse
{
    public Guid Id { get; init; }
    public Guid DocumentId { get; init; }
    public Guid AssigneeId { get; init; }
    public string AssigneeName { get; init; } = string.Empty;
    public WorkerPosition AssigneePosition { get; init; }
    public int Step { get; init; }
    public DocumentFlowStatus Status { get; init; }
    public string? Comment { get; init; }
    public DateTime? SignedAt { get; init; }
}
