using Domain.Entities.ClinicalReference;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class MedicationConfiguration : IEntityTypeConfiguration<Medication>
{
    public void Configure(EntityTypeBuilder<Medication> builder)
    {
        builder.ToTable("Medications");
        builder.Property(x => x.GenericName).HasMaxLength(200);
        builder.Property(x => x.BrandName).HasMaxLength(200);
        builder.Property(x => x.DosageForm).HasMaxLength(100);
        builder.Property(x => x.Strength).HasMaxLength(100);
    }
}
