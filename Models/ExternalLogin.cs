namespace HealthSense.Models;

public class ExternalLogin
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }
    public User User { get; set; } = default!;

    public string Provider { get; set; } = default!;
    public string ProviderUserId { get; set; } = default!;
}