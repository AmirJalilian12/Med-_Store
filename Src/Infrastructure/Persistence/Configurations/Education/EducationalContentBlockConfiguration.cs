using Domain.Entities.Education;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class EducationalContentBlockConfiguration : IEntityTypeConfiguration<EducationalContentBlock>
{
    public void Configure(EntityTypeBuilder<EducationalContentBlock> builder)
    {
        builder.ToTable("EducationalContentBlocks");
        builder.Property(x => x.Heading).HasMaxLength(200);
        builder.Property(x => x.Caption).HasMaxLength(1000);
        builder.Property(x => x.AltText).HasMaxLength(500);
        builder.HasOne<EducationalMedia>().WithMany().HasForeignKey(x => x.EducationalMediaId).OnDelete(DeleteBehavior.NoAction);
        builder.HasIndex(x => new { x.ArticleRevisionId, x.DisplayOrder }).IsUnique();
    }
}
