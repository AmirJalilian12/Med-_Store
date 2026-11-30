using Domain.Entities.ClinicalReference;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class ConditionDefinitionConfiguration : IEntityTypeConfiguration<ConditionDefinition>
{
    public void Configure(EntityTypeBuilder<ConditionDefinition> builder)
    {
        builder.ToTable("ConditionDefinitions");
        builder.Property(x => x.Name).HasMaxLength(200);
        builder.Property(x => x.TerminologySystem).HasMaxLength(100);
        builder.Property(x => x.TerminologyCode).HasMaxLength(100);
    }
}
