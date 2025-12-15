using SoundWave.Platform.u202321510.Assignments.Domain.model.Aggregates;
using SoundWave.Platform.u202321510.Assignments.Domain.model.Queries;
using SoundWave.Platform.u202321510.Assignments.Domain.Repositories;
using SoundWave.Platform.u202321510.Assignments.Domain.Services.Queries;

namespace SoundWave.Platform.u202321510.Assignments.Application.Internal.Queries;

public class DevicesQueryService(IDeviceRepository deviceRepository) : IDevicesQueryService
{
    public async Task<Devices?> Handle(GetDeviceByFingerprint fingerprint)
    {
        return await deviceRepository.FindDeviceByFingerprint(fingerprint.Fingerprint);
    }

    public async Task<IEnumerable<Devices>> Handle(GetAllDevicesQuery query)
    {
        return await deviceRepository.ListAsync();
    }
}