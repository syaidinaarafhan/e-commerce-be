public interface IGuestSessionService
{
    string GetOrCreateSessionId(HttpContext httpContext);
}

public class GuestSessionService : IGuestSessionService
{
    private const string SessionCookieName = "GuestSessionId";

    public string GetOrCreateSessionId(HttpContext httpContext)
    {
        // Cek apakah cookie sudah ada
        if (httpContext.Request.Cookies.TryGetValue(SessionCookieName, out var sessionId))
        {
            return sessionId;
        }

        // Generate SessionId baru
        sessionId = Guid.NewGuid().ToString();

        // Set cookie
        httpContext.Response.Cookies.Append(SessionCookieName, sessionId, new CookieOptions
        {
            HttpOnly = true,
            Secure = false, // true untuk HTTPS
            SameSite = SameSiteMode.Lax,
            Expires = DateTimeOffset.UtcNow.AddHours(24), // Cookie 24 jam
            IsEssential = true
        });

        return sessionId;
    }
}