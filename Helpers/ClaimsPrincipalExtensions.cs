using System.Security.Claims;

namespace WebChat.Helpers;

public static class ClaimsPrincipalExtensions
{
    public static Guid GetUserId(this ClaimsPrincipal user)
    {
        var sub = user.Claims.FirstOrDefault(c => c.Type == "sub")?.Value;
        if (string.IsNullOrWhiteSpace(sub))
            throw new InvalidOperationException("Missing sub claim.");
        return Guid.Parse(sub);
    }
}
