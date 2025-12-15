using Cortex.Mediator;
using SoundWave.Platform.u202321510.Tracking.Application.Internal.OutboundServices;
using SoundWave.Platform.u202321510.Tracking.Domain.Model.Aggregates;
using SoundWave.Platform.u202321510.Tracking.Domain.Model.Commands;
using SoundWave.Platform.u202321510.Tracking.Domain.Model.Events;
using SoundWave.Platform.u202321510.Tracking.Domain.Repositories;
using SoundWave.Platform.u202321510.Tracking.Domain.Services;
using IUnitOfWork = SoundWave.Platform.u202321510.Shared.Domain.Repositories.IUnitOfWork;

namespace SoundWave.Platform.u202321510.Tracking.Application.Internal.Commands;

/// <summary>
///     ListenRecord command service
/// </summary>
/// <param name="listenRecordsRepository">
///     Profile repository
/// </param>
/// <param name="unitOfWork">
///     Unit of work
/// </param>
public class ListenRecordsCommandService(
    IListenRecordsRepository listenRecordsRepository,
    IListenRecordService listenRecordsService,
    IMediator domainEventListenRecord,
    IUnitOfWork unitOfWork
    )
    : IListenRecordsCommandService
{
    public async Task<ListenRecords?> Handle(CreateListenRecordCommand command)
    {
        if (!await listenRecordsService.ExistsDeviceByDeviceFingerprint(command.DeviceFingerprint.Fingerprint))
        {
            throw new Exception("El Dispositive no exists");
        }
        var listenRecord = new ListenRecords(command);
        try
        {
            await listenRecordsRepository.AddAsync(listenRecord);
            await unitOfWork.CompleteAsync();
            // Publish the domain event after the Listen Record is created
            await domainEventListenRecord.PublishAsync(new ListenRecordRegisteredEvent(listenRecord.DeviceFingerprint,
                listenRecord.TargetBitrateKbps));
            
            return listenRecord;
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            return null;
        }
    }
}