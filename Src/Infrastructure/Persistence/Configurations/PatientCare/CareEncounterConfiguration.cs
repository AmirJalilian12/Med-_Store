using Domain.Entities.PatientCare;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class CareEncounterConfiguration : IEntityTypeConfiguration<CareEncounter>
{
    public void Configure(EntityTypeBuilder<CareEncounter> builder)
    {
        builder.ToTable("CareEncounters", t => t.HasCheckConstraint("CK_CareEncounters_Time", "[EndedAt] IS NULL OR [EndedAt] >= [StartedAt]"));
        builder.HasOne<MedicalRecord>().WithMany().HasForeignKey(x => x.MedicalRecordId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne<Appointment>().WithMany().HasForeignKey(x => x.AppointmentId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne<Clinician>().WithMany().HasForeignKey(x => x.ClinicianId).OnDelete(DeleteBehavior.NoAction);
        builder.HasIndex(x => x.AppointmentId).IsUnique();
    }
}
