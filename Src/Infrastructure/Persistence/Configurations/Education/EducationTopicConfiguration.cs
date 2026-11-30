using Domain.Entities.Education;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class EducationTopicConfiguration : IEntityTypeConfiguration<EducationTopic>
{
    public void Configure(EntityTypeBuilder<EducationTopic> builder)
    {
        builder.ToTable("EducationTopics");
        builder.Property(x => x.Title).HasMaxLength(200);
        builder.Property(x => x.Slug).HasMaxLength(160);
        builder.Property(x => x.Description).HasMaxLength(1000);
        builder.HasIndex(x => x.Slug).IsUnique();
    }
}
