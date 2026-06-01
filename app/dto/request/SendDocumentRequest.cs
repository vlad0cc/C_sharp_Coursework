namespace SimpleEDMS.dto.request;

public record SendDocumentRequest
{
    public Guid TargetWorkerId { get; init; }
    public bool RequireSignature { get; init; } = true;
    public string? Comment { get; init; }
}
