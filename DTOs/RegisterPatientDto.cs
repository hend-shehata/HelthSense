using System.ComponentModel.DataAnnotations;

namespace HealthSense.DTOs;

public static class PasswordRules
{
    public const string Pattern = @"^(?=.*[A-Za-z])(?=.*\d).{8,128}$";
    public const string Message = "Password must be 8-128 characters with at least one letter and one digit.";
}

public class RegisterPatientDto
{
    // ---- Step 1 ----
    [Required, StringLength(150, MinimumLength = 2)]
    public string FullName { get; set; } = default!;

    [Required, Phone, MaxLength(20)]
    public string Phone { get; set; } = default!;

    [Required, EmailAddress, MaxLength(256)]
    public string Email { get; set; } = default!;

    [Required, RegularExpression(PasswordRules.Pattern, ErrorMessage = PasswordRules.Message)]
    public string Password { get; set; } = default!;

    [Required]
    public DateOnly? BirthDate { get; set; }          // "2000-05-10"

    [Required, RegularExpression("^(Male|Female)$", ErrorMessage = "Gender must be Male or Female.")]
    public string Gender { get; set; } = default!;

    [Range(50, 250)] public double? HeightCm { get; set; }
    [Range(20, 300)] public double? WeightKg { get; set; }

    // ---- Step 2 ----
    [RegularExpression(@"^(A|B|AB|O)[+-]$", ErrorMessage = "Invalid blood type.")]
    public string? BloodType { get; set; }

    [MaxLength(50)] public List<Guid> DiseaseIds { get; set; } = new();
    [MaxLength(50)] public List<Guid> MedicineIds { get; set; } = new();
    [MaxLength(50)] public List<Guid> AllergyIds { get; set; } = new();

    // زرار Add في "Do you have a monitor?" (اختياري)
    [MaxLength(20)] public string? MonitorCode { get; set; }          // مثلاً HS-123456
    [MaxLength(50)] public string? MonitorRelationshipType { get; set; }   // مثلاً Daughter
}