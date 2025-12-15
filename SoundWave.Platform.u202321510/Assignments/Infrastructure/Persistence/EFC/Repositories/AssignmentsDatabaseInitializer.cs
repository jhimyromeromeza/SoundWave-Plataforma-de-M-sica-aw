using Microsoft.EntityFrameworkCore;
using SoundWave.Platform.u202321510.Assignments.Domain.model.Aggregates;
using SoundWave.Platform.u202321510.Assignments.Domain.model.Commands;
using SoundWave.Platform.u202321510.Shared.Domain.Model.ValueObjects;
using SoundWave.Platform.u202321510.Shared.Infrastructure.Persistence.EFC.Configuration;

namespace SoundWave.Platform.u202321510.Assignments.Infrastructure.Persistence.EFC.Repositories;

public static class AssignmentsDatabaseInitializer
{
    public static async Task InitializeAsync(AppDbContext appDbContext)
    {
        
        if(await appDbContext.Set<Devices>().AnyAsync()) return;

        var device1 = new Devices(new CreateDeviceCommand(new DeviceFingerprint("IOS-IPHONE13PRO-67E0B52BDB67"), 102, 256));
        var device2 = new Devices(new CreateDeviceCommand(new DeviceFingerprint("ANDROID-PIXEL7-693D91E2AADC"), 204, 320));
        var device3 = new Devices(new CreateDeviceCommand(new DeviceFingerprint("WEB-CHROME-37AA35CEE6C2"), 303, 192));
        var device4 = new Devices(new CreateDeviceCommand(new DeviceFingerprint("DESKTOP-WIN11-FA8C71C2C479"), 101, 320));

        await appDbContext.AddAsync(device1);
        await appDbContext.AddAsync(device2);
        await appDbContext.AddAsync(device3);
        await appDbContext.AddAsync(device4);

        await appDbContext.SaveChangesAsync();

    }
}