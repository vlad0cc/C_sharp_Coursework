namespace SimpleEDMS.dto.response;

public record WorkerChainResponse
{
    public Guid WorkerId { get; init; }
    public IReadOnlyList<WorkerResponse> Chain { get; init; } = [];
}
