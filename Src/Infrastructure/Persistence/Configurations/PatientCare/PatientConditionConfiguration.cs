using Domain.Entities.ClinicalReference;
using Domain.Entities.PatientCare;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class PatientConditionConfiguration : IEntityTypeConfiguration<PatientCondition>
{
    public void Configure(EntityTypeBuilder<PatientCondition> builder)
    {
        builder.ToTable("PatientConditions");
        builder.Property(x => x.ClinicalName).HasMaxLength(200);
        builder.HasOne<MedicalRecord>().WithMany().HasForeignKey(x => x.MedicalRecordId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne<ConditionDefinition>().WithMany().HasForeignKey(x => x.ConditionDefinitionId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne<Clinician>().WithMany().HasForeignKey(x => x.RecordedByClinicianId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne<CareEncounter>().WithMany().HasForeignKey(x => new { x.MedicalRecordId, x.CareEncounterId })
            .HasPrincipalKey(x => new { x.MedicalRecordId, x.Id }).OnDelete(DeleteBehavior.NoAction);
    }
}
