namespace HealthSense.Models;

public class Monitor
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }
    public User User { get; set; } = default!;

    public string? NotifyPrefs { get; set; }

    public ICollection<MonitoringRelationship> MonitoringRelationships { get; set; } = new List<MonitoringRelationship>();
}