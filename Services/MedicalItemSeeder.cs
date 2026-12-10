using HealthSense.Data;
using HealthSense.Models;
using Microsoft.EntityFrameworkCore;

namespace HealthSense.Services;

public static class MedicalItemSeeder
{
    private static readonly (MedicalItemType Type, string[] Names)[] Data =
    [
        (MedicalItemType.Disease, ["Diabetes Type 1", "Diabetes Type 2", "Hypertension", "Heart Disease",
            "Asthma", "COPD", "Chronic Kidney Disease", "Arthritis", "Epilepsy", "Previous Stroke", "Thyroid Disorder"]),
        (MedicalItemType.Medicine, ["Metformin", "Insulin", "Amlodipine", "Atenolol", "Aspirin",
            "Atorvastatin", "Salbutamol Inhaler", "Warfarin", "Levothyroxine", "Omeprazole"]),
        (MedicalItemType.Allergy, ["Penicillin", "Aspirin", "Sulfa Drugs", "Peanuts", "Shellfish",
            "Eggs", "Latex", "Pollen", "Dust"])
    ];

    public static async Task SeedAsync(AppDbContext db)
    {
        var existing = (await db.MedicalItems.Select(i => new { i.Type, i.Name }).ToListAsync())
            .Select(x => (x.Type, x.Name)).ToHashSet();

        foreach (var (type, names) in Data)
            foreach (var name in names)
                if (!existing.Contains((type, name)))
                    db.MedicalItems.Add(new MedicalItem { Id = Guid.NewGuid(), Type = type, Name = name });

        await db.SaveChangesAsync();
    }
}