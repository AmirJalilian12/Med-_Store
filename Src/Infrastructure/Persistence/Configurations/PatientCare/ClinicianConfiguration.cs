using Domain.Entities.PatientCare;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class ClinicianConfiguration : IEntityTypeConfiguration<Clinician>
{
    public void Configure(EntityTypeBuilder<Clinician> builder)
    {
        builder.ToTable("Clinicians");
        builder.Property(x => x.DisplayName).HasMaxLength(200);
        builder.Property(x => x.ProfessionalRegistrationNumber).HasMaxLength(64);
        builder.Property(x => x.Specialty).HasMaxLength(150);
        builder.Property(x => x.AccountId).HasMaxLength(256).UseCollation("Latin1_General_100_BIN2");
        builder.HasIndex(x => x.AccountId).IsUnique();
    }
}
