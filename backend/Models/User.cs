using System.ComponentModel.DataAnnotations;

namespace RegisterApi.Models;

public class User
{
    public Guid Id { get; set; }
    
    [MaxLength(50)]
    public string LoginName { get; set; } = string.Empty;
    
    [MaxLength(100)]
    public string FirstName { get; set; } = string.Empty;
    
    [MaxLength(100)]
    public string LastName { get; set; } = string.Empty;
    
    [MaxLength(255)]
    public string Email { get; set; } = string.Empty;
    
    public string PasswordHash { get; set; } = string.Empty;
    
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
