using Domain.Entities.ClinicalReference;
using Domain.Entities.PatientCare;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class PrescriptionItemConfiguration : IEntityTypeConfiguration<PrescriptionItem>
{
    public void Configure(EntityTypeBuilder<PrescriptionItem> builder)
    {
        builder.ToTable("PrescriptionItems", t => t.HasCheckConstraint("CK_PrescriptionItems_Dates", "[EndsOn] IS NULL OR [StartsOn] IS NULL OR [EndsOn] >= [StartsOn]"));
        builder.Property(x => x.MedicationDisplayName).HasMaxLength(200);
        builder.Property(x => x.StrengthAtIssue).HasMaxLength(100);
        builder.Property(x => x.DoseUnit).HasMaxLength(50);
        builder.Property(x => x.AdministrationRoute).HasMaxLength(100);
        builder.Property(x => x.Frequency).HasMaxLength(200);
        builder.HasOne<Medication>().WithMany().HasForeignKey(x => x.MedicationId).OnDelete(DeleteBehavior.NoAction);
        builder.Property(x => x.DoseAmount).HasPrecision(18, 6);
    }
}
