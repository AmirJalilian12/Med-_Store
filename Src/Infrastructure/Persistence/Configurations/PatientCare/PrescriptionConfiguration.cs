using Domain.Entities.PatientCare;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class PrescriptionConfiguration : IEntityTypeConfiguration<Prescription>
{
    public void Configure(EntityTypeBuilder<Prescription> builder)
    {
        builder.ToTable("Prescriptions", table => table.HasCheckConstraint(
            "CK_Prescriptions_Shared", "[SharedWithPatientAt] IS NULL OR ([Status] = 2 AND [IssuedAt] IS NOT NULL AND [CancelledAt] IS NULL AND [SharedWithPatientAt] >= [IssuedAt])"));
        builder.Property(x => x.CancellationReason).HasMaxLength(1000);
        builder.HasOne<CareEncounter>().WithMany().HasForeignKey(x => x.CareEncounterId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne<Clinician>().WithMany().HasForeignKey(x => x.PrescriberClinicianId).OnDelete(DeleteBehavior.NoAction);
        builder.HasMany(x => x.Items).WithOne().HasForeignKey(x => x.PrescriptionId).OnDelete(DeleteBehavior.NoAction);
    }
}
