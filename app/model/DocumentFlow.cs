namespace SimpleEDMS.model;

public class DocumentFlow
{
    public Guid Id { get; set; }
    public Guid DocumentId { get; set; }
    public Document? Document { get; set; }
    public Guid AssigneeId { get; set; }
    public Worker? Assignee { get; set; }
    public int Step { get; set; }
    public DocumentFlowStatus Status { get; set; }
    public string? Comment { get; set; }
    public DateTime? SignedAt { get; set; }
}
