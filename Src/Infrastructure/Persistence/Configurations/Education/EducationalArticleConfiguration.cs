using Domain.Entities.ClinicalReference;
using Domain.Entities.Education;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class EducationalArticleConfiguration : IEntityTypeConfiguration<EducationalArticle>
{
    public void Configure(EntityTypeBuilder<EducationalArticle> builder)
    {
        builder.ToTable("EducationalArticles");
        builder.Property(x => x.Slug).HasMaxLength(160);
        builder.Property(x => x.LanguageCode).HasMaxLength(16);
        builder.HasOne<EducationTopic>().WithMany().HasForeignKey(x => x.TopicId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne<ConditionDefinition>().WithMany().HasForeignKey(x => x.ConditionDefinitionId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne<ProcedureDefinition>().WithMany().HasForeignKey(x => x.ProcedureDefinitionId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne<Medication>().WithMany().HasForeignKey(x => x.MedicationId).OnDelete(DeleteBehavior.NoAction);
        builder.HasIndex(x => new { x.LanguageCode, x.Slug }).IsUnique();
        builder.HasMany(x => x.Revisions).WithOne().HasForeignKey(x => x.ArticleId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne<EducationalArticleRevision>().WithMany().HasForeignKey(x => new { x.Id, x.PublishedRevisionId })
            .HasPrincipalKey(x => new { x.ArticleId, x.Id }).OnDelete(DeleteBehavior.NoAction);
    }
}
