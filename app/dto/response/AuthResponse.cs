namespace SimpleEDMS.dto.response;

public record AuthResponse
{
    public string AccessToken { get; init; } = string.Empty;
    public DateTime ExpiresAt { get; init; }
    public WorkerResponse Worker { get; init; } = new();
}
