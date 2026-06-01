using System.Security.Claims;

namespace SimpleEDMS.api;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetRequiredWorkerId(this ClaimsPrincipal principal)
    {
        var raw = principal.FindFirstValue(ClaimTypes.NameIdentifier)
            ?? principal.FindFirstValue("sub");

        return Guid.TryParse(raw, out var workerId)
            ? workerId
            : throw new UnauthorizedAccessException("Не удалось определить текущего пользователя.");
    }
}
