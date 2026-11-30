using Domain.Entities.Education;
using Domain.Entities.PatientCare;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class EducationalArticleRevisionConfiguration : IEntityTypeConfiguration<EducationalArticleRevision>
{
    public void Configure(EntityTypeBuilder<EducationalArticleRevision> builder)
    {
        builder.ToTable("EducationalArticleRevisions", t => t.HasCheckConstraint("CK_EducationalArticleRevisions_Version", "[VersionNumber] > 0"));
        builder.Property(x => x.Title).HasMaxLength(200);
        builder.Property(x => x.Summary).HasMaxLength(2000);
        builder.Property(x => x.ReviewComment).HasMaxLength(2000);
        builder.HasOne<Clinician>().WithMany().HasForeignKey(x => x.ReviewedByClinicianId).OnDelete(DeleteBehavior.NoAction);
        builder.HasIndex(x => new { x.ArticleId, x.VersionNumber }).IsUnique();
        builder.HasMany(x => x.Blocks).WithOne().HasForeignKey(x => x.ArticleRevisionId).OnDelete(DeleteBehavior.NoAction);
        builder.HasMany(x => x.Sources).WithOne().HasForeignKey(x => x.ArticleRevisionId).OnDelete(DeleteBehavior.NoAction);
    }
}
