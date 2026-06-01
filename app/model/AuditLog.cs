namespace SimpleEDMS.model;

public class AuditLog
{
    public Guid Id { get; set; }
    public Guid WorkerId { get; set; }
    public Worker? Worker { get; set; }
    public Guid? DocumentId { get; set; }
    public string Action { get; set; } = string.Empty;
    public DateTime Timestamp { get; set; }
    public string? Details { get; set; }
}
