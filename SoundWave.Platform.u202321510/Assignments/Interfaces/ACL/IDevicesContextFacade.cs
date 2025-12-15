using SoundWave.Platform.u202321510.Assignments.Domain.model.Aggregates;

namespace SoundWave.Platform.u202321510.Assignments.Interfaces.ACL;

public interface IDevicesContextFacade
{
    Task<Devices?> GetDeviceByFingerprint(string fingerprint);
}