using Domain.Entities.Education;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class EducationalSourceConfiguration : IEntityTypeConfiguration<EducationalSource>
{
    public void Configure(EntityTypeBuilder<EducationalSource> builder)
    {
        builder.ToTable("EducationalSources");
        builder.Property(x => x.Title).HasMaxLength(300);
        builder.Property(x => x.Publisher).HasMaxLength(200);
        builder.Property(x => x.Url).HasMaxLength(2048);
    }
}
