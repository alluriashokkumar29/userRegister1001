using RegisterApi.DTOs;

namespace RegisterApi.Services;

public interface IRegistrationService
{
    Task<(bool Success, string Message)> RegisterUserAsync(RegisterRequest request);
}
