using SoundWave.Platform.u202321510.Shared.Domain.Model.ValueObjects;
using SoundWave.Platform.u202321510.Tracking.Domain.Model.ValueObjects;

namespace SoundWave.Platform.u202321510.Tracking.Interfaces.REST.Resources;

public record CreateListenRecordResource(
    DeviceFingerprint DeviceFingerprint,
    EPlaybackMode PlaybackMode,
    int TargetBitrateKbps,
    int CurrentBitrateKbps,
    EPlayerState PlayerState,
    DateTime GeneratedAt
);