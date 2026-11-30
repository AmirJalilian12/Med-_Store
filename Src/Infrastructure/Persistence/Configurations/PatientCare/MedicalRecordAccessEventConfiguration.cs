using Domain.Entities.PatientCare;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class MedicalRecordAccessEventConfiguration : IEntityTypeConfiguration<MedicalRecordAccessEvent>
{
    public void Configure(EntityTypeBuilder<MedicalRecordAccessEvent> builder)
    {
        builder.ToTable("MedicalRecordAccessEvents");
        builder.Property(x => x.ActorAccountId).HasMaxLength(256);
        builder.HasOne<MedicalRecord>().WithMany().HasForeignKey(x => x.MedicalRecordId).OnDelete(DeleteBehavior.NoAction);
        builder.HasIndex(x => new { x.MedicalRecordId, x.OccurredAt, x.Id });
    }
}
