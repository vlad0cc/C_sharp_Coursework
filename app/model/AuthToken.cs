namespace SimpleEDMS.model;

public class AuthToken
{
    public string AccessToken { get; init; } = string.Empty;
    public DateTime ExpiresAt { get; init; }
}
