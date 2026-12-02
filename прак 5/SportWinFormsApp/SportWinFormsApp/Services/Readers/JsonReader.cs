using System.Text.Json;
using SportWinFormsApp.Models.Activity;
using SportWinFormsApp.Models.Database;
using SportWinFormsApp.Models.Reading;

namespace SportWinFormsApp.Services.Readers;

public sealed class JsonReader : IWorkoutReader
{
    public WorkoutData Read(string fileName)
    {
        var content = File.ReadAllText(fileName);
        var activity = JsonSerializer.Deserialize<ActivityModel>(content, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        });

        if (activity?.DeviceLog is null)
        {
            throw new JsonException("В файле отсутствуют данные DeviceLog.");
        }

        var header = activity.DeviceLog.Header;
        var workout = new WorkoutRecord
        {
            SourceFileName = Path.GetFileName(fileName),
            ActivityType = header?.ActivityType,
            ActivityDateTime = header?.DateTime,
            DurationSeconds = header?.Duration,
            DistanceMeters = header?.Distance,
            Energy = header?.Energy,
            StepCount = header?.StepCount
        };

        var windows = activity.DeviceLog.Windows?
            .Select(entry => entry.Window)
            .Where(window => window is not null
                && (string.Equals(window.Type, "Lap", StringComparison.OrdinalIgnoreCase)
                    || string.Equals(window.Type, "Autolap", StringComparison.OrdinalIgnoreCase))
                && window.Distance.HasValue)
            .Select(window => window!)
            .ToList() ?? [];

        if (windows.Any(window => string.Equals(window.Type, "Autolap", StringComparison.OrdinalIgnoreCase)))
        {
            windows = windows
                .Where(window => string.Equals(window.Type, "Autolap", StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        var intervals = windows.Select((window, index) => new LapRecord
        {
            IntervalNumber = index + 1,
            Type = string.Equals(window.Type, "Autolap", StringComparison.OrdinalIgnoreCase)
                ? "Автокруг"
                : "Круг",
            DistanceMeters = window.Distance!.Value,
            DifferenceMeters = index == 0 ? null : window.Distance.Value - windows[index - 1].Distance!.Value
        }).ToList();

        workout.Laps = intervals;
        return new WorkoutData
        {
            Workout = workout,
            Intervals = intervals
        };
    }
}
