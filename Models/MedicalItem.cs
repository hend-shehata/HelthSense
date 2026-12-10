namespace HealthSense.Models;

public class MedicalItem
{
    public Guid Id { get; set; }
    public MedicalItemType Type { get; set; }
    public string Name { get; set; } = default!;

    public ICollection<PatientMedicalItem> PatientItems { get; set; } = new List<PatientMedicalItem>();
}