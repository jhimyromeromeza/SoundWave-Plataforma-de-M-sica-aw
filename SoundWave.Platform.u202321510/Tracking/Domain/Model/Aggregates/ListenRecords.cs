using SoundWave.Platform.u202321510.Shared.Domain.Model.ValueObjects;
using SoundWave.Platform.u202321510.Tracking.Domain.Model.Commands;
using SoundWave.Platform.u202321510.Tracking.Domain.Model.ValueObjects;

namespace SoundWave.Platform.u202321510.Tracking.Domain.Model.Aggregates;

public partial class ListenRecords
{
    public int Id { get; set; }
    public DeviceFingerprint DeviceFingerprint { get; set; }
    public EPlaybackMode PlaybackMode { get; set; }
    public int TargetBitrateKbps { get; set; }
    public int CurrentBitrateKbps { get; set; }
    public EPlayerState PlayerState { get; set; }
    public DateTime GeneratedAt { get; set; }

    protected ListenRecords() { }

    public ListenRecords(CreateListenRecordCommand command)
    {
        this.DeviceFingerprint = command.DeviceFingerprint;
        this.PlaybackMode = command.PlaybackMode;
        this.TargetBitrateKbps = command.TargetBitrateKbps;
        this.CurrentBitrateKbps = command.CurrentBitrateKbps;
        this.PlayerState = command.PlayerState;
        this.GeneratedAt = command.GeneratedAt;
    }
}