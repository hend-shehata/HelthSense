namespace HealthSense.Models;

public class MonitoringRelationship
{
    public Guid Id { get; set; }

    public Guid PatientId { get; set; }
    public Patient Patient { get; set; } = default!;

    public Guid MonitorId { get; set; }
    public Monitor Monitor { get; set; } = default!;

    public RequestSender RequestedBy { get; set; }
    public RelationshipStatus Status { get; set; } = RelationshipStatus.Pending;
    public string? RelationshipType { get; set; }
    public bool LivesWithPatient { get; set; }

    public DateTime RequestedAt { get; set; } = DateTime.UtcNow;
    public DateTime? DecidedAt { get; set; }
    public DateTime? ExpiresAt { get; set; }
}