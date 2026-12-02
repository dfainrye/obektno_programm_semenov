using SportWinFormsApp.Attributes;

namespace SportWinFormsApp.Models.Database;

public sealed class LapRecord
{
    [ColumnTitle("ID"), ColumnWidth(60)]
    public int Id { get; set; }

    [ColumnTitle("ID тренировки"), ColumnWidth(110)]
    public int WorkoutRecordId { get; set; }

    [ColumnTitle("№ круга"), ColumnWidth(90)]
    public int IntervalNumber { get; set; }

    [ColumnTitle("Тип интервала"), ColumnWidth(140)]
    public string Type { get; set; } = string.Empty;

    [ColumnTitle("Расстояние, м"), ColumnWidth(130)]
    public double DistanceMeters { get; set; }

    [ColumnTitle("Изменение, м"), ColumnWidth(130)]
    public double? DifferenceMeters { get; set; }

    [ColumnTitle("Тренировка"), ColumnVisible(false)]
    public WorkoutRecord? Workout { get; set; }
}
