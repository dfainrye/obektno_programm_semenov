using System.Globalization;
using Dynastream.Fit;
using SportWinFormsApp.Models.Database;
using SportWinFormsApp.Models.Reading;

namespace SportWinFormsApp.Services.Readers;

public sealed class FitReader : IWorkoutReader
{
    public WorkoutData Read(string fileName)
    {
        var fitData = ReadFitData(fileName);
        var session = fitData.Sessions.FirstOrDefault();

        if (session is null)
        {
            throw new InvalidDataException("В FIT-файле отсутствует информация о тренировке.");
        }

        var startTime = session.GetStartTime()?.GetDateTime();
        var sport = session.GetSport()?.ToString();
        var workout = new WorkoutRecord
        {
            SourceFileName = Path.GetFileName(fileName),
            ActivityType = sport switch
            {
                "Running" => 3,
                "Walking" => 12,
                "Cycling" => 2,
                "Badminton" or "Racquet" => 34,
                _ => null
            },
            ActivityDateTime = startTime?.ToString("O", CultureInfo.InvariantCulture),
            DurationSeconds = Convert.ToDouble(session.GetTotalElapsedTime() ?? 0),
            DistanceMeters = Convert.ToDouble(session.GetTotalDistance() ?? 0)
        };

        var intervals = fitData.Laps.Select((lap, index) => new LapRecord
        {
            IntervalNumber = index + 1,
            Type = "Круг",
            DistanceMeters = Convert.ToDouble(lap.GetTotalDistance() ?? 0),
            DifferenceMeters = index == 0
                ? null
                : Convert.ToDouble(lap.GetTotalDistance() ?? 0)
                    - Convert.ToDouble(fitData.Laps[index - 1].GetTotalDistance() ?? 0)
        }).ToList();

        workout.Laps = intervals;
        return new WorkoutData
        {
            Workout = workout,
            Intervals = intervals
        };
    }

    private static FitData ReadFitData(string fileName)
    {
        var fitData = new FitData();
        var decode = new Decode();
        var broadcaster = new MesgBroadcaster();
        decode.MesgEvent += broadcaster.OnMesg;
        decode.MesgDefinitionEvent += broadcaster.OnMesgDefinition;
        broadcaster.RecordMesgEvent += fitData.OnRecordMesg;
        broadcaster.SessionMesgEvent += fitData.OnSessionMesg;
        broadcaster.LapMesgEvent += fitData.OnLapMesg;

        using var stream = System.IO.File.OpenRead(fileName);
        decode.Read(stream);
        return fitData;
    }
}
