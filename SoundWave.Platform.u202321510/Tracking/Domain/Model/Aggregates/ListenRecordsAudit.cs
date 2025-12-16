using EntityFrameworkCore.CreatedUpdatedDate.Contracts;

namespace SoundWave.Platform.u202321510.Tracking.Domain.Model.Aggregates;

public partial class ListenRecords: IEntityWithCreatedUpdatedDate
{
    public DateTimeOffset? CreatedDate { get; set; }
    public DateTimeOffset? UpdatedDate { get; set; }
}