using Microsoft.EntityFrameworkCore;
using SoundWave.Platform.u202321510.Assignments.Domain.model.Aggregates;

namespace SoundWave.Platform.u202321510.Assignments.Infrastructure.Persistence.EFC.Configuration.Extensions;

public static class ModelBuilderExtensions
{
    public static void ApplyAssignmentsConfiguration(this ModelBuilder builder)
    {
        // Assignments Context
        builder.Entity<Devices>().HasKey(d => d.Id);
        builder.Entity<Devices>().Property(d => d.Id).IsRequired().ValueGeneratedOnAdd();
        // OwnsOne to value object DeviceFingerprint
        builder.Entity<Devices>().OwnsOne(d => d.Fingerprint, d =>
        {
            d.Property(df => df.Fingerprint)
                .HasColumnName("Fingerprint")
                .IsRequired();
        });
        
        builder.Entity<Devices>().Property(d => d.ProfileId).IsRequired();
        builder.Entity<Devices>().Property(d => d.PreferredBitrateKbps).IsRequired();
        
    }
}