using SportWinFormsApp.Attributes;

namespace SportWinFormsApp.Models.Database;

public sealed class WorkoutRecord
{
    [ColumnTitle("ID"), ColumnWidth(60)]
    public int Id { get; set; }

    [ColumnTitle("Файл тренировки"), ColumnWidth(200)]
    public string SourceFileName { get; set; } = string.Empty;

    [ColumnTitle("Тип активности"), ColumnWidth(120)]
    public int? ActivityType { get; set; }

    [ColumnTitle("Дата и время"), ColumnWidth(170)]
    public string? ActivityDateTime { get; set; }

    [ColumnTitle("Длительность, с"), ColumnWidth(120)]
    public double? DurationSeconds { get; set; }

    [ColumnTitle("Расстояние, м"), ColumnWidth(130)]
    public double? DistanceMeters { get; set; }

    [ColumnTitle("Энергия"), ColumnWidth(90)]
    public double? Energy { get; set; }

    [ColumnTitle("Шаги"), ColumnWidth(90)]
    public int? StepCount { get; set; }

    [ColumnTitle("Круги"), ColumnVisible(false)]
    public List<LapRecord> Laps { get; set; } = [];
}
