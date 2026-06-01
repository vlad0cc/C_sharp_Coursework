namespace SimpleEDMS.dto.response;

public record AuditLogResponse
{
    public Guid Id { get; init; }
    public Guid WorkerId { get; init; }
    public string WorkerName { get; init; } = string.Empty;
    public Guid? DocumentId { get; init; }
    public string Action { get; init; } = string.Empty;
    public DateTime Timestamp { get; init; }
    public string? Details { get; init; }
}
