using SimpleEDMS.model;

namespace SimpleEDMS.dto.response;

public record InboxDocumentResponse
{
    public Guid Id { get; init; }
    public string Title { get; init; } = string.Empty;
    public DocumentType Type { get; init; }
    public DocumentStatus Status { get; init; }
    public Guid AuthorId { get; init; }
    public string AuthorName { get; init; } = string.Empty;
    public DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; init; }
    public string? AttachmentPath { get; init; }
    public int CurrentStep { get; init; }
}
