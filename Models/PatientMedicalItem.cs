namespace HealthSense.Models;

public class PatientMedicalItem
{
    public Guid PatientId { get; set; }
    public Patient Patient { get; set; } = default!;

    public Guid ItemId { get; set; }
    public MedicalItem Item { get; set; } = default!;
}