using SoundWave.Platform.u202321510.Tracking.Domain.Model.Aggregates;
using SoundWave.Platform.u202321510.Tracking.Domain.Model.Commands;

namespace SoundWave.Platform.u202321510.Tracking.Domain.Services;

public interface IListenRecordsCommandService
{
    Task<ListenRecords?> Handle(CreateListenRecordCommand command);
}