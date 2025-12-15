namespace SoundWave.Platform.u202321510.Tracking.Application.Internal.OutboundServices;

public interface IListenRecordService
{
    Task<bool> ExistsDeviceByDeviceFingerprint(string deviceFingerprint);
}