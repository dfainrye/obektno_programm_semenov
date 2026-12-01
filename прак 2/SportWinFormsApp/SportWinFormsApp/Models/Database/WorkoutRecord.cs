namespace SportWinFormsApp.Models.Database;

public sealed class WorkoutRecord
{
    public int Id { get; set; }

    public string SourceFileName { get; set; } = string.Empty;

    public int? ActivityType { get; set; }

    public string? ActivityDateTime { get; set; }

    public double? DurationSeconds { get; set; }

    public double? DistanceMeters { get; set; }

    public double? Energy { get; set; }

    public int? StepCount { get; set; }

    public List<LapRecord> Laps { get; set; } = [];
}
