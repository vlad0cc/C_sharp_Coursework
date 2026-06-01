using SimpleEDMS.model;

namespace SimpleEDMS.dto.request;

public record UpdateDocumentRequest
{
    public string Title { get; init; } = string.Empty;
    public string Content { get; init; } = string.Empty;
    public DocumentType Type { get; init; }
}
