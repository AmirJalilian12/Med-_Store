using Domain.Entities.PatientCare;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class ClinicalAttachmentConfiguration : IEntityTypeConfiguration<ClinicalAttachment>
{
    public void Configure(EntityTypeBuilder<ClinicalAttachment> builder)
    {
        builder.ToTable("ClinicalAttachments", table => table.HasCheckConstraint(
            "CK_ClinicalAttachments_InstructionCase", "[PatientCareInstructionId] IS NULL OR [SurgicalCaseId] IS NOT NULL"));
        builder.Property(x => x.StorageKey).HasMaxLength(512);
        builder.Property(x => x.ContentType).HasMaxLength(128);
        builder.Property(x => x.DisplayName).HasMaxLength(200);
        builder.HasOne<MedicalRecord>().WithMany().HasForeignKey(x => x.MedicalRecordId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne<PatientCareInstruction>().WithMany().HasForeignKey(x => new { x.SurgicalCaseId, x.PatientCareInstructionId })
            .HasPrincipalKey(x => new { x.SurgicalCaseId, x.Id }).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne<CareEncounter>().WithMany().HasForeignKey(x => new { x.MedicalRecordId, x.CareEncounterId })
            .HasPrincipalKey(x => new { x.MedicalRecordId, x.Id }).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne<SurgicalCase>().WithMany().HasForeignKey(x => new { x.MedicalRecordId, x.SurgicalCaseId })
            .HasPrincipalKey(x => new { x.MedicalRecordId, x.Id }).OnDelete(DeleteBehavior.NoAction);
    }
}
