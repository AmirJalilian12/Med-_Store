using Domain.Entities.PatientCare;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class PatientConsentConfiguration : IEntityTypeConfiguration<PatientConsent>
{
    public void Configure(EntityTypeBuilder<PatientConsent> builder)
    {
        builder.ToTable("PatientConsents", t => t.HasCheckConstraint("CK_PatientConsents_Dates", "[RevokedAt] IS NULL OR [RevokedAt] >= [GrantedAt]"));
        builder.Property(x => x.ConsentTextVersion).HasMaxLength(100);
        builder.HasOne<MedicalRecord>().WithMany().HasForeignKey(x => x.MedicalRecordId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne<ClinicalAttachment>().WithMany().HasForeignKey(x => new { x.MedicalRecordId, x.ClinicalAttachmentId })
            .HasPrincipalKey(x => new { x.MedicalRecordId, x.Id }).OnDelete(DeleteBehavior.NoAction);
    }
}
