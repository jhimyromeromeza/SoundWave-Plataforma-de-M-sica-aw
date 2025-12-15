using SoundWave.Platform.u202321510.Shared.Domain.Model.ValueObjects;

namespace SoundWave.Platform.u202321510.Assignments.Domain.model.Commands;

/// <summary>
/// Command to create a new Device.
/// </summary>
/// <param name="Fingerprint">The fingerprint of the device</param>
/// <param name="ProfileId">The profileId of the device.</param>
/// <param name="PreferredBitrateKbps">The PreferredBitrateKbps of the device</param>
public record CreateDeviceCommand(
    DeviceFingerprint Fingerprint,
    int ProfileId,
    int PreferredBitrateKbps
    );