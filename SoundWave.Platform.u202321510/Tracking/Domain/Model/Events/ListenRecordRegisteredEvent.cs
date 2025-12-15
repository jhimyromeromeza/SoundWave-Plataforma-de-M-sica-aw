using SoundWave.Platform.u202321510.Shared.Domain.Model.Events;
using SoundWave.Platform.u202321510.Shared.Domain.Model.ValueObjects;

namespace SoundWave.Platform.u202321510.Tracking.Domain.Model.Events;

public class ListenRecordRegisteredEvent: IEvent
{
    public DeviceFingerprint DeviceFingerprint { get; set; }
    public int TargetBitrateKbps { get; set; }
    
    public ListenRecordRegisteredEvent(DeviceFingerprint deviceFingerprint, int targetBitrateKbps)
    {
        this.DeviceFingerprint = deviceFingerprint;
        this.TargetBitrateKbps = targetBitrateKbps;
    }    
}