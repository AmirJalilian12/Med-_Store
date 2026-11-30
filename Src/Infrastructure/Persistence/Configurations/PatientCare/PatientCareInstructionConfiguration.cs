using Domain.Entities.Education;
using Domain.Entities.PatientCare;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class PatientCareInstructionConfiguration : IEntityTypeConfiguration<PatientCareInstruction>
{
    public void Configure(EntityTypeBuilder<PatientCareInstruction> builder)
    {
        builder.ToTable("PatientCareInstructions", table => table.HasCheckConstraint(
            "CK_PatientCareInstructions_Shared", "[SharedWithPatientAt] IS NULL OR ([IssuedAt] IS NOT NULL AND [WithdrawnAt] IS NULL AND [SharedWithPatientAt] >= [IssuedAt])"));
        builder.Property(x => x.Title).HasMaxLength(200);
        builder.HasOne<SurgicalCase>().WithMany().HasForeignKey(x => x.SurgicalCaseId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne<Clinician>().WithMany().HasForeignKey(x => x.AuthorClinicianId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne<EducationalArticleRevision>().WithMany().HasForeignKey(x => x.SourceEducationalRevisionId).OnDelete(DeleteBehavior.NoAction);
    }
}
