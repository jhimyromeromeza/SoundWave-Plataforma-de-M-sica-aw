using SoundWave.Platform.u202321510.Assignments.Domain.model.Aggregates;
using SoundWave.Platform.u202321510.Assignments.Domain.model.Queries;

namespace SoundWave.Platform.u202321510.Assignments.Domain.Services.Queries;

public interface IDevicesQueryService
{
    Task<Devices?> Handle(GetDeviceByFingerprint fingerprint);
    Task<IEnumerable<Devices>> Handle(GetAllDevicesQuery query);
}