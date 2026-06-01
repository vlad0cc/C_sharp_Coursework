namespace SimpleEDMS.model;

public class Document
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public DocumentType Type { get; set; }
    public DocumentStatus Status { get; set; } = DocumentStatus.Draft;
    public Guid AuthorId { get; set; }
    public Worker? Author { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public string? AttachmentPath { get; set; }
    public ICollection<DocumentFlow> FlowSteps { get; set; } = new List<DocumentFlow>();
}
