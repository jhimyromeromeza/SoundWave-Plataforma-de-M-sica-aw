using Microsoft.EntityFrameworkCore;
using SoundWave.Platform.u202321510.Tracking.Domain.Model.Aggregates;

namespace SoundWave.Platform.u202321510.Tracking.Infrastructure.Persistence.EFC.Configuration.Extensions;

public static class ModelBuilderExtensions
{
    public static void ApplyTrackingConfiguration(this ModelBuilder builder)
    {
        // Tracking Context
        builder.Entity<ListenRecords>().HasKey(l => l.Id);
        builder.Entity<ListenRecords>().Property(l => l.Id).IsRequired().ValueGeneratedOnAdd();
        //OwnsOne type to value object DeviceFingerprint 
        builder.Entity<ListenRecords>().OwnsOne(l => l.DeviceFingerprint, lr =>
        {
            lr.Property(d => d.Fingerprint)
                .HasColumnName("DeviceFingerprint")
                .IsRequired();
        });
        
        builder.Entity<ListenRecords>().Property(l => l.PlaybackMode).HasConversion<string>().IsRequired();
        builder.Entity<ListenRecords>().Property(l => l.TargetBitrateKbps).IsRequired();
        builder.Entity<ListenRecords>().Property(l => l.CurrentBitrateKbps).IsRequired();
        builder.Entity<ListenRecords>().Property(l => l.PlayerState).HasConversion<string>().IsRequired();
        builder.Entity<ListenRecords>().Property(l => l.GeneratedAt).IsRequired();
    }
}