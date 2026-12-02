using SportWinFormsApp.Models.Database;

namespace SportWinFormsApp.Models.Reading;

public sealed class WorkoutData
{
    public WorkoutRecord Workout { get; init; } = null!;

    public List<LapRecord> Intervals { get; init; } = [];
}
