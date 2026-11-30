using Domain.Entities.Education;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class EducationalMediaConfiguration : IEntityTypeConfiguration<EducationalMedia>
{
    public void Configure(EntityTypeBuilder<EducationalMedia> builder)
    {
        builder.ToTable("EducationalMedia");
        builder.Property(x => x.StorageKey).HasMaxLength(512);
        builder.Property(x => x.ContentType).HasMaxLength(128);
    }
}
