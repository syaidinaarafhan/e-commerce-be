using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class GuestController : ControllerBase
{
    private readonly IGuestSessionService _sessionService;

    public GuestController(IGuestSessionService sessionService)
    {
        _sessionService = sessionService;
    }

    // POST: api/guest/login
    [HttpPost("login")]
    public IActionResult LoginAsGuest()
    {
        var sessionId = _sessionService.GetOrCreateSessionId(HttpContext);

        return Ok(new 
        { 
            message = "Guest session created successfully",
            sessionId = sessionId
        });
    }
}