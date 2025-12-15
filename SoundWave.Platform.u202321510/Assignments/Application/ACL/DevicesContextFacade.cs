using SoundWave.Platform.u202321510.Assignments.Domain.model.Aggregates;
using SoundWave.Platform.u202321510.Assignments.Domain.model.Queries;
using SoundWave.Platform.u202321510.Assignments.Domain.Services.Queries;
using SoundWave.Platform.u202321510.Assignments.Interfaces.ACL;

namespace SoundWave.Platform.u202321510.Assignments.Application.ACL;

public class DevicesContextFacade: IDevicesContextFacade
{
    private readonly IDevicesQueryService _devicesQueryService;

    public DevicesContextFacade(IDevicesQueryService devicesQueryService)
    {
        this._devicesQueryService = devicesQueryService;
    }


    public async Task<Devices?> GetDeviceByFingerprint(string fingerprint)
    {
        return await this._devicesQueryService.Handle(new GetDeviceByFingerprint(fingerprint));
    }
}