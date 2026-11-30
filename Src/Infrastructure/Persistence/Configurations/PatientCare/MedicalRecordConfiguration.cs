using Domain.Entities.PatientCare;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class MedicalRecordConfiguration : IEntityTypeConfiguration<MedicalRecord>
{
    public void Configure(EntityTypeBuilder<MedicalRecord> builder)
    {
        builder.ToTable("MedicalRecords", t => t.HasCheckConstraint("CK_MedicalRecords_Dates", "[ClosedAt] IS NULL OR [ClosedAt] >= [OpenedAt]"));
        builder.Property(x => x.RecordNumber).HasMaxLength(64);
        builder.HasOne<Patient>().WithMany().HasForeignKey(x => x.PatientId).OnDelete(DeleteBehavior.NoAction);
        builder.HasIndex(x => x.PatientId).IsUnique();
        builder.HasIndex(x => x.RecordNumber).IsUnique();
    }
}
