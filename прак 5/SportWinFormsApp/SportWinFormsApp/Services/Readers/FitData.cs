using Dynastream.Fit;

namespace SportWinFormsApp.Services.Readers;

public sealed class FitData
{
    public List<RecordMesg> Records { get; } = [];

    public List<SessionMesg> Sessions { get; } = [];

    public List<LapMesg> Laps { get; } = [];

    public void OnRecordMesg(object sender, MesgEventArgs e)
    {
        Records.Add((RecordMesg)e.mesg);
    }

    public void OnSessionMesg(object sender, MesgEventArgs e)
    {
        Sessions.Add((SessionMesg)e.mesg);
    }

    public void OnLapMesg(object sender, MesgEventArgs e)
    {
        Laps.Add((LapMesg)e.mesg);
    }
}
