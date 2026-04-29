using Microsoft.AspNetCore.Mvc;
using RegisterApi.DTOs;
using RegisterApi.Services;

namespace RegisterApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IRegistrationService _registrationService;

    public AuthController(IRegistrationService registrationService)
    {
        _registrationService = registrationService;
    }

    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState.Values
                .SelectMany(v => v.Errors)
                .Select(e => e.ErrorMessage)
                .ToList();
            
            return BadRequest(new
            {
                success = false,
                message = "Validation failed",
                errors = errors
            });
        }

        var (success, message) = await _registrationService.RegisterUserAsync(request);

        if (!success)
        {
            return BadRequest(new
            {
                success = false,
                message = message
            });
        }

        return Ok(new
        {
            success = true,
            message = message
        });
    }
}
