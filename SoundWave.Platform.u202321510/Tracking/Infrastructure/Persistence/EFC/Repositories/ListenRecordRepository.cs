using SoundWave.Platform.u202321510.Shared.Infrastructure.Persistence.EFC.Configuration;
using SoundWave.Platform.u202321510.Shared.Infrastructure.Persistence.EFC.Repositories;
using SoundWave.Platform.u202321510.Tracking.Domain.Model.Aggregates;
using SoundWave.Platform.u202321510.Tracking.Domain.Repositories;

namespace SoundWave.Platform.u202321510.Tracking.Infrastructure.Persistence.EFC.Repositories;

public class ListenRecordRepository(AppDbContext appDbContext): BaseRepository<ListenRecords>(appDbContext), IListenRecordsRepository
{
    
}