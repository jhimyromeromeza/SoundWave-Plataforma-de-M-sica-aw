using SoundWave.Platform.u202321510.Tracking.Application.Internal.Commands;
using SoundWave.Platform.u202321510.Tracking.Application.Internal.OutboundServices;
using SoundWave.Platform.u202321510.Tracking.Domain.Repositories;
using SoundWave.Platform.u202321510.Tracking.Domain.Services;
using SoundWave.Platform.u202321510.Tracking.Infrastructure.Assignments.Services;
using SoundWave.Platform.u202321510.Tracking.Infrastructure.Persistence.EFC.Repositories;

namespace SoundWave.Platform.u202321510.Tracking.Infrastructure.Interfaces.ASP.Configuration.Extensions;

public static class WebApplicationBuilderExtensions
{
    public static void AddTrackingContextServices(this WebApplicationBuilder builder)
    {
        // Tracking Context
        builder.Services.AddScoped<IListenRecordsRepository, ListenRecordRepository>();
        builder.Services.AddScoped<IListenRecordsCommandService, ListenRecordsCommandService>();
        builder.Services.AddScoped<IListenRecordService, ListenRecordsService>();
    }
}