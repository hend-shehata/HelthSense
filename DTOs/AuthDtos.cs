using System.ComponentModel.DataAnnotations;

namespace HealthSense.DTOs;

public class LoginRequest
{
    [Required, EmailAddress, MaxLength(256)] public string Email { get; set; } = default!;
    [Required, MaxLength(128)] public string Password { get; set; } = default!;
    public bool RememberMe { get; set; }
}

public class RefreshRequest { [Required] public string RefreshToken { get; set; } = default!; }

public class ForgotPasswordRequest { [Required, EmailAddress] public string Email { get; set; } = default!; }

public class ResetPasswordRequest
{
    [Required]
    public string Token { get; set; } = default!;

    [Required, RegularExpression(PasswordRules.Pattern, ErrorMessage = PasswordRules.Message)]
    public string NewPassword { get; set; } = default!;
}

public class ExternalLoginRequest
{
    [Required] public string Provider { get; set; } = default!;   // Google | Apple
    [Required] public string IdToken { get; set; } = default!;
    public bool RememberMe { get; set; }
    public string? FullName { get; set; }                         // Apple بيبعت الاسم أول مرة بس
}

public class UserSummaryDto
{
    public Guid Id { get; set; }
    public string UserCode { get; set; } = default!;
    public string FullName { get; set; } = default!;
    public string Email { get; set; } = default!;
    public string Role { get; set; } = default!;
}

public class AuthResponse
{
    public string AccessToken { get; set; } = default!;
    public DateTime AccessTokenExpiresAt { get; set; }
    public string RefreshToken { get; set; } = default!;
    public DateTime RefreshTokenExpiresAt { get; set; }
    public UserSummaryDto User { get; set; } = default!;
}