using System.ComponentModel.DataAnnotations;

namespace HealthSense.DTOs;

public class RegisterMonitorDto
{
    [Required, StringLength(150, MinimumLength = 2)]
    public string FullName { get; set; } = default!;

    [Required, Phone, MaxLength(20)]
    public string Phone { get; set; } = default!;

    [Required, EmailAddress, MaxLength(256)]
    public string Email { get; set; } = default!;

    [Required, RegularExpression(PasswordRules.Pattern, ErrorMessage = PasswordRules.Message)]
    public string Password { get; set; } = default!;

    [Required]
    public DateOnly? BirthDate { get; set; }          // "1998-03-15"

    [Required, RegularExpression("^(Male|Female)$", ErrorMessage = "Gender must be Male or Female.")]
    public string Gender { get; set; } = default!;

    // الـ Patient ID في الشاشة (مثلاً HS-691113)
    [Required, RegularExpression(@"(?i)^HS-\d{4,8}$", ErrorMessage = "Invalid patient ID format.")]
    public string PatientCode { get; set; } = default!;

    [Required, MaxLength(50)]
    public string RelationshipType { get; set; } = default!;

    [Required]
    public bool? LivesWithPatient { get; set; }       // Yes, live-with / No, remote
}