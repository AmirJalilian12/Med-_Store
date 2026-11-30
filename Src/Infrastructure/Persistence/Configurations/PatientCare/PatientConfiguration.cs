using Domain.Entities.PatientCare;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class PatientConfiguration : IEntityTypeConfiguration<Patient>
{
    public void Configure(EntityTypeBuilder<Patient> builder)
    {
        builder.ToTable("Patients", t => t.HasCheckConstraint("CK_Patients_AccountInvitation",
            "([AccountLinkHash] IS NULL AND [AccountLinkSubject] IS NULL AND [AccountLinkExpiresAt] IS NULL) OR " +
            "([AccountLinkHash] IS NOT NULL AND [AccountLinkSubject] IS NOT NULL AND [AccountLinkExpiresAt] IS NOT NULL AND [AccountId] IS NULL)"));
        builder.Property(x => x.GivenName).HasMaxLength(100);
        builder.Property(x => x.FamilyName).HasMaxLength(100);
        builder.Property(x => x.PhoneNumber).HasMaxLength(32);
        builder.Property(x => x.AccountId).HasMaxLength(256).UseCollation("Latin1_General_100_BIN2");
        builder.Property(x => x.AccountLinkSubject).HasMaxLength(256).UseCollation("Latin1_General_100_BIN2");
        builder.Property(x => x.AccountLinkHash).HasMaxLength(64).IsUnicode(false).UseCollation("Latin1_General_100_BIN2");
        builder.HasIndex(x => x.AccountId).IsUnique().HasFilter("[AccountId] IS NOT NULL");
        builder.HasIndex(x => x.AccountLinkHash).IsUnique().HasFilter("[AccountLinkHash] IS NOT NULL");
    }
}
