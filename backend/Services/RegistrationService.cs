using Microsoft.EntityFrameworkCore;
using RegisterApi.Data;
using RegisterApi.DTOs;
using RegisterApi.Models;

namespace RegisterApi.Services;

public class RegistrationService : IRegistrationService
{
    private readonly AppDbContext _context;
    private readonly IPasswordHasher _passwordHasher;

    public RegistrationService(AppDbContext context, IPasswordHasher passwordHasher)
    {
        _context = context;
        _passwordHasher = passwordHasher;
    }

    public async Task<(bool Success, string Message)> RegisterUserAsync(RegisterRequest request)
    {
        // Check if login name already exists
        var existingLoginName = await _context.Users
            .AnyAsync(u => u.LoginName == request.LoginName);
        
        if (existingLoginName)
        {
            return (false, "Login name is already taken");
        }

        // Check if email already exists
        var existingEmail = await _context.Users
            .AnyAsync(u => u.Email == request.Email);
        
        if (existingEmail)
        {
            return (false, "Email is already registered");
        }

        // Create new user
        var user = new User
        {
            Id = Guid.NewGuid(),
            LoginName = request.LoginName,
            FirstName = request.FirstName,
            LastName = request.LastName,
            Email = request.Email,
            PasswordHash = _passwordHasher.HashPassword(request.Password),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _context.Users.Add(user);
        await _context.SaveChangesAsync();

        return (true, "Registration successful");
    }
}
