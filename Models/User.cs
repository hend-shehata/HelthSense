namespace HealthSense.Models;

public class User
{
    public Guid Id { get; set; }
    public string UserCode { get; set; } = default!;
    public string FullName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string? Phone { get; set; }
    public string? PasswordHash { get; set; }
    public DateOnly BirthDate { get; set; }
    public string Gender { get; set; } = default!;
    public UserRole Role { get; set; } = UserRole.User;
    public string AccountStatus { get; set; } = "Active";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Patient? Patient { get; set; }
    public Monitor? Monitor { get; set; }
    public ICollection<PasswordResetToken> PasswordResetTokens { get; set; } = new List<PasswordResetToken>();
    public ICollection<ExternalLogin> ExternalLogins { get; set; } = new List<ExternalLogin>();
    public ICollection<RefreshToken> RefreshTokens { get; set; } = new List<RefreshToken>();
}