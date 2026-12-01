namespace SportWinFormsApp.Models.Database;

public sealed class LapRecord
{
    public int Id { get; set; }

    public int WorkoutRecordId { get; set; }

    public int IntervalNumber { get; set; }

    public string Type { get; set; } = string.Empty;

    public double DistanceMeters { get; set; }

    public double? DifferenceMeters { get; set; }

    public WorkoutRecord? Workout { get; set; }
}
