using Microsoft.EntityFrameworkCore;
using SoundWave.Platform.u202321510.Assignments.Domain.model.Aggregates;
using SoundWave.Platform.u202321510.Assignments.Domain.Repositories;
using SoundWave.Platform.u202321510.Shared.Infrastructure.Persistence.EFC.Configuration;
using SoundWave.Platform.u202321510.Shared.Infrastructure.Persistence.EFC.Repositories;

namespace SoundWave.Platform.u202321510.Assignments.Infrastructure.Persistence.EFC.Repositories;

public class DevicesRepository(AppDbContext appDbContext): BaseRepository<Devices>(appDbContext), IDeviceRepository
{
    public async Task<Devices?> FindDeviceByFingerprint(string fingerprint)
    {
        return await appDbContext.Set<Devices>().FirstOrDefaultAsync(d => d.Fingerprint.Fingerprint == fingerprint);
    }
}