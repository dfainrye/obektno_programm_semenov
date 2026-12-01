namespace SportWinFormsApp.Models.Activity;

internal class ActivityModel
{
    public DeviceLogModel? DeviceLog { get; set; }
}

internal class DeviceLogModel
{
    public ActivityHeader? Header { get; set; }
    public List<WindowEntry>? Windows { get; set; }
}

internal class ActivityHeader
{
    public int? ActivityType { get; set; }
    public string? DateTime { get; set; }
    public double? Duration { get; set; }
    public double? Distance { get; set; }
    public double? Energy { get; set; }
    public int? StepCount { get; set; }
}

internal class WindowEntry
{
    public Window? Window { get; set; }
}
