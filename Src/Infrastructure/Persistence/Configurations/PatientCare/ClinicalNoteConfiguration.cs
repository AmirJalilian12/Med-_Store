using Domain.Entities.PatientCare;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class ClinicalNoteConfiguration : IEntityTypeConfiguration<ClinicalNote>
{
    public void Configure(EntityTypeBuilder<ClinicalNote> builder)
    {
        builder.ToTable("ClinicalNotes");
        builder.HasOne<CareEncounter>().WithMany().HasForeignKey(x => x.CareEncounterId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne<Clinician>().WithMany().HasForeignKey(x => x.AuthorClinicianId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne<ClinicalNote>().WithMany().HasForeignKey(x => new { x.CareEncounterId, x.AmendsNoteId })
            .HasPrincipalKey(x => new { x.CareEncounterId, x.Id }).OnDelete(DeleteBehavior.NoAction);
    }
}
