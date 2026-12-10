namespace HealthSense.Models;

public class Patient
{
    public Guid Id { get; set; }

    public Guid UserId { get; set; }
    public User User { get; set; } = default!;

    public double? HeightCm { get; set; }
    public double? WeightKg { get; set; }
    public string? BloodType { get; set; }

    public ICollection<PatientMedicalItem> MedicalItems { get; set; } = new List<PatientMedicalItem>();
    public ICollection<MonitoringRelationship> MonitoringRelationships { get; set; } = new List<MonitoringRelationship>();
}