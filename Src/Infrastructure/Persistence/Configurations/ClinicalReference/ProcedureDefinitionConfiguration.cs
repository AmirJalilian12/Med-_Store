using Domain.Entities.ClinicalReference;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class ProcedureDefinitionConfiguration : IEntityTypeConfiguration<ProcedureDefinition>
{
    public void Configure(EntityTypeBuilder<ProcedureDefinition> builder)
    {
        builder.ToTable("ProcedureDefinitions");
        builder.Property(x => x.Name).HasMaxLength(200);
        builder.Property(x => x.TerminologySystem).HasMaxLength(100);
        builder.Property(x => x.TerminologyCode).HasMaxLength(100);
    }
}
