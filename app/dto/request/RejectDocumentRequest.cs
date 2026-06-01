namespace SimpleEDMS.dto.request;

public record RejectDocumentRequest
{
    public string Comment { get; init; } = string.Empty;
}
