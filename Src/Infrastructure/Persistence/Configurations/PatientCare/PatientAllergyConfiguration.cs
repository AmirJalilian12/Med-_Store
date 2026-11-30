using Domain.Entities.ClinicalReference;
using Domain.Entities.PatientCare;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class PatientAllergyConfiguration : IEntityTypeConfiguration<PatientAllergy>
{
    public void Configure(EntityTypeBuilder<PatientAllergy> builder)
    {
        builder.ToTable("PatientAllergies");
        builder.Property(x => x.SubstanceName).HasMaxLength(200);
        builder.Property(x => x.ReactionDescription).HasMaxLength(1000);
        builder.HasOne<MedicalRecord>().WithMany().HasForeignKey(x => x.MedicalRecordId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne<Clinician>().WithMany().HasForeignKey(x => x.RecordedByClinicianId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne<Medication>().WithMany().HasForeignKey(x => x.MedicationId).OnDelete(DeleteBehavior.NoAction);
    }
}
