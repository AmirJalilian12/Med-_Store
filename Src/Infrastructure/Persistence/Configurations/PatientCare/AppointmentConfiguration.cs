using Domain.Entities.PatientCare;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Infrastructure.Persistence.Configurations;

public sealed class AppointmentConfiguration : IEntityTypeConfiguration<Appointment>
{
    public void Configure(EntityTypeBuilder<Appointment> builder)
    {
        builder.ToTable("Appointments", t => t.HasCheckConstraint("CK_Appointments_Time", "[ScheduledEndsAt] > [ScheduledStartsAt]"));
        builder.Property(x => x.CancellationReason).HasMaxLength(1000);
        builder.HasOne<Patient>().WithMany().HasForeignKey(x => x.PatientId).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne<Clinician>().WithMany().HasForeignKey(x => x.ClinicianId).OnDelete(DeleteBehavior.NoAction);
        builder.HasIndex(x => new { x.PatientId, x.ScheduledStartsAt, x.Id });
        builder.HasIndex(x => new { x.ClinicianId, x.ScheduledStartsAt, x.ScheduledEndsAt });
    }
}
