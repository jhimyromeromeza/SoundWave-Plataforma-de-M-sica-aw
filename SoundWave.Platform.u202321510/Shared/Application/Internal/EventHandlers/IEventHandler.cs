using Cortex.Mediator.Notifications;
using SoundWave.Platform.u202321510.Shared.Domain.Model.Events;

namespace SoundWave.Platform.u202321510.Shared.Application.Internal.EventHandlers;

public interface IEventHandler<in TEvent> : INotificationHandler<TEvent> where TEvent : IEvent
{
    
}