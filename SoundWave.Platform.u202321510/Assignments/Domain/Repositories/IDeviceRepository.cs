using SoundWave.Platform.u202321510.Assignments.Domain.model.Aggregates;
using SoundWave.Platform.u202321510.Shared.Domain.Repositories;

namespace SoundWave.Platform.u202321510.Assignments.Domain.Repositories;

public interface IDeviceRepository: IBaseRepository<Devices>
{
    Task<Devices?> FindDeviceByFingerprint(string fingerprint);
}