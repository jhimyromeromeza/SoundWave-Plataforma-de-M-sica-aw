using SoundWave.Platform.u202321510.Assignments.Application.ACL;
using SoundWave.Platform.u202321510.Assignments.Application.Internal.Queries;
using SoundWave.Platform.u202321510.Assignments.Domain.Repositories;
using SoundWave.Platform.u202321510.Assignments.Domain.Services.Queries;
using SoundWave.Platform.u202321510.Assignments.Infrastructure.Persistence.EFC.Repositories;
using SoundWave.Platform.u202321510.Assignments.Interfaces.ACL;

namespace SoundWave.Platform.u202321510.Assignments.Infrastructure.Interfaces.ASP.Configuration.Extensions;

public static class WebApplicationBuilderExtensions
{
    public static void AddAssignmentsContextServices(this WebApplicationBuilder builder)
    {
        builder.Services.AddScoped<IDeviceRepository, DevicesRepository>();
        builder.Services.AddScoped<IDevicesQueryService, DevicesQueryService>();
        builder.Services.AddScoped<IDevicesContextFacade, DevicesContextFacade>();
    }
}