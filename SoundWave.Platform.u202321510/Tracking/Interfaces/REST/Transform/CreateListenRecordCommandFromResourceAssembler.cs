using SoundWave.Platform.u202321510.Tracking.Domain.Model.Commands;
using SoundWave.Platform.u202321510.Tracking.Interfaces.REST.Resources;

namespace SoundWave.Platform.u202321510.Tracking.Interfaces.REST.Transform;

public class CreateListenRecordCommandFromResourceAssembler
{
    public static CreateListenRecordCommand ToCommandFromResource(CreateListenRecordResource resource)
    {
        return new CreateListenRecordCommand(
            resource.DeviceFingerprint,
            resource.PlaybackMode,
            resource.TargetBitrateKbps,
            resource.CurrentBitrateKbps,
            resource.PlayerState,
            resource.GeneratedAt
            );
    }
}