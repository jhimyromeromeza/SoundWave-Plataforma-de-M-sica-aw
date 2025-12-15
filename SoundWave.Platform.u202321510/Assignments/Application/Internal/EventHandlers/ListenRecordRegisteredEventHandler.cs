using SoundWave.Platform.u202321510.Assignments.Domain.model.Queries;
using SoundWave.Platform.u202321510.Assignments.Domain.Repositories;
using SoundWave.Platform.u202321510.Assignments.Domain.Services.Queries;
using SoundWave.Platform.u202321510.Shared.Application.Internal.EventHandlers;
using SoundWave.Platform.u202321510.Shared.Domain.Repositories;
using SoundWave.Platform.u202321510.Tracking.Domain.Model.Events;

namespace SoundWave.Platform.u202321510.Assignments.Application.Internal.EventHandlers;

public class ListenRecordRegisteredEventHandler(
    IDevicesQueryService devicesQueryService,
    IDeviceRepository deviceRepository,
    IUnitOfWork unitOfWork
    ): IEventHandler<ListenRecordRegisteredEvent>
{
    public Task Handle(ListenRecordRegisteredEvent domainEvent, CancellationToken cancellationToken)
    {
        return On(domainEvent);
    }

    private async Task On(ListenRecordRegisteredEvent domainEvent)
    {
        Console.WriteLine("Created Listen Record: {0}, {1}", domainEvent.DeviceFingerprint, domainEvent.TargetBitrateKbps);
        var device = await devicesQueryService.Handle(new GetDeviceByFingerprint(domainEvent.DeviceFingerprint.Fingerprint));
        if (device is null)
        {
            Console.WriteLine("Device Not Found");
            return;
        }
        // Actualizar propiedades con los datos del evento
        device.PreferredBitrateKbps = domainEvent.TargetBitrateKbps;
        deviceRepository.Update(device);
        await unitOfWork.CompleteAsync();
    }
}