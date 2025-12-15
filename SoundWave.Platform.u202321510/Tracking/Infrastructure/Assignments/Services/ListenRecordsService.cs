using SoundWave.Platform.u202321510.Assignments.Interfaces.ACL;
using SoundWave.Platform.u202321510.Tracking.Application.Internal.OutboundServices;

namespace SoundWave.Platform.u202321510.Tracking.Infrastructure.Assignments.Services;

public class ListenRecordsService(IDevicesContextFacade contextFacade): IListenRecordService
{
    public async Task<bool> ExistsDeviceByDeviceFingerprint(string deviceFingerprint)
    {
        var device = await contextFacade.GetDeviceByFingerprint(deviceFingerprint);
        return device != null;
    }
}