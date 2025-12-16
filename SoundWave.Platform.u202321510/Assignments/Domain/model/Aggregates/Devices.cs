using SoundWave.Platform.u202321510.Assignments.Domain.model.Commands;
using SoundWave.Platform.u202321510.Shared.Domain.Model.ValueObjects;

namespace SoundWave.Platform.u202321510.Assignments.Domain.model.Aggregates;

/// <summary>
/// Represents a device aggregate within the Assignments domain.
/// </summary>
public partial class Devices
{
    /// <summary>
    /// Gets the unique identifier of the device.
    /// </summary>
    public int Id { get; set; }
    
    /// <summary>
    /// Gets or sets the fingerprint that uniquely identifies the device.
    /// </summary>
    public DeviceFingerprint? Fingerprint { get; set; }
    
    /// <summary>
    /// Gets the identifier of the profile associated with the device.
    /// </summary>
    public int ProfileId { get; set; }
    
    /// <summary>
    /// Gets the preferred bitrate, in kilobits per second, for media playback on this device.
    /// </summary>
    public int PreferredBitrateKbps { get; set; }
    
    /// <summary>
    /// Initializes a new instance of the <see cref="Devices"/> class.
    /// </summary>
    protected Devices() { }

    /// <summary>
    /// Initializes a new instance of the <see cref="Devices"/> class from a create device command.
    /// </summary>
    /// <param name="command">The command containing the data required to create a device.</param>
    public Devices(CreateDeviceCommand command)
    {
        this.Fingerprint = command.Fingerprint;
        this.ProfileId = command.ProfileId;
        this.PreferredBitrateKbps = command.PreferredBitrateKbps;
    }
}