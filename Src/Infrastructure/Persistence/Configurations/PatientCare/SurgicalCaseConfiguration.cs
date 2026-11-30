using Domain.Entities.ClinicalReference;
using Domain.Entities.PatientCare;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class SurgicalCaseConfiguration : IEntityTypeConfiguration<SurgicalCase>
{
    public void Configure(EntityTypeBuilder<SurgicalCase> builder)
    {
        builder.ToTable("SurgicalCases");
        builder.Property(x => x.FacilityName).HasMaxLength(200);
        builder.HasOne<MedicalRecord>().WithMany().HasForeignKey(x => x.MedicalRecordId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne<ProcedureDefinition>().WithMany().HasForeignKey(x => x.ProcedureDefinitionId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne<Clinician>().WithMany().HasForeignKey(x => x.SurgeonId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne<CareEncounter>().WithMany().HasForeignKey(x => new { x.MedicalRecordId, x.CareEncounterId })
            .HasPrincipalKey(x => new { x.MedicalRecordId, x.Id }).OnDelete(DeleteBehavior.NoAction);
    }
}
