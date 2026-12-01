using System.Globalization;
using System.Text.Json;
using SportWinFormsApp.Models.Activity;

namespace SportWinFormsApp
{
    public partial class Form1 : Form
    {
        private List<LapDistanceRow> lapRows = [];

        public Form1()
        {
            InitializeComponent();
            InitializeDataView();
        }

        private void InitializeDataView()
        {
            openFileDialog1.Title = "Выберите файл тренировки";
            openFileDialog1.Filter = "Файлы JSON (*.json)|*.json";
            loadButton.Click += LoadWorkoutButton_Click;
            searchBox.TextChanged += (_, _) => ApplyLapFilter();
        }

        private void LoadWorkoutButton_Click(object? sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            try
            {
                var json = File.ReadAllText(openFileDialog1.FileName);
                var activity = JsonSerializer.Deserialize<ActivityModel>(json, new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                });

                if (activity?.DeviceLog is null)
                {
                    throw new JsonException("В файле отсутствует раздел DeviceLog.");
                }

                fileNameLabel.Text = $"Файл: {Path.GetFileName(openFileDialog1.FileName)}";
                searchBox.Clear();
                ShowActivitySummary(activity.DeviceLog.Header);
                ShowLapAnalysis(activity.DeviceLog.Windows);
            }
            catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or JsonException)
            {
                lapsGrid.DataSource = null;
                lapRows = [];
                UpdateStatCards([]);
                summaryLabel.Text = "Не удалось прочитать данные тренировки.";
                analysisLabel.Text = string.Empty;
                messageLabel.Text = $"Ошибка: {exception.Message}";
            }
        }

        private void ShowActivitySummary(ActivityHeader? header)
        {
            if (header is null)
            {
                summaryLabel.Text = "Общие сведения о тренировке отсутствуют.";
                return;
            }

            var activityType = header.ActivityType switch
            {
                3 => "Бег",
                12 => "Ходьба",
                34 => "Бадминтон",
                null => "Не указан",
                _ => $"Тип {header.ActivityType}"
            };
            var date = DateTimeOffset.TryParse(header.DateTime, CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsedDate)
                ? parsedDate.ToString("dd.MM.yyyy HH:mm", CultureInfo.CurrentCulture)
                : header.DateTime ?? "Не указана";
            var duration = header.Duration.HasValue
                ? TimeSpan.FromSeconds(header.Duration.Value).ToString("hh\\:mm\\:ss")
                : "Не указана";
            var distance = header.Distance.HasValue
                ? $"{header.Distance.Value:N0} м ({header.Distance.Value / 1000:N2} км)"
                : "Не указана";
            var additionalInfo = new List<string>();
            if (header.Energy.HasValue)
            {
                additionalInfo.Add($"Энергия: {header.Energy.Value:N0}");
            }
            if (header.StepCount.HasValue)
            {
                additionalInfo.Add($"Шаги: {header.StepCount.Value:N0}");
            }

            var extra = additionalInfo.Count > 0
                ? $"{Environment.NewLine}{string.Join("    ", additionalInfo)}"
                : string.Empty;
            summaryLabel.Text = $"Активность: {activityType}    Дата: {date}{Environment.NewLine}" +
                $"Продолжительность: {duration}    Дистанция: {distance}{extra}";
        }

        private void ShowLapAnalysis(List<WindowEntry>? windows)
        {
            var intervals = windows?
                .Select(entry => entry.Window)
                .Where(window => window is not null
                    && (string.Equals(window.Type, "Lap", StringComparison.OrdinalIgnoreCase)
                        || string.Equals(window.Type, "Autolap", StringComparison.OrdinalIgnoreCase))
                    && window.Distance.HasValue)
                .Select(window => window!)
                .ToList() ?? [];

            if (intervals.Any(window => string.Equals(window.Type, "Autolap", StringComparison.OrdinalIgnoreCase)))
            {
                intervals = intervals
                    .Where(window => string.Equals(window.Type, "Autolap", StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            if (intervals.Count == 0)
            {
                lapsGrid.DataSource = null;
                lapRows = [];
                UpdateStatCards([]);
                analysisLabel.Text = string.Empty;
                messageLabel.Text = "В тренировке нет кругов с доступной дистанцией.";
                return;
            }

            var rows = intervals.Select((interval, index) => new LapDistanceRow
            {
                IntervalNumber = index + 1,
                Type = string.Equals(interval.Type, "Autolap", StringComparison.OrdinalIgnoreCase)
                    ? "Автокруг"
                    : "Круг",
                DistanceMeters = interval.Distance!.Value,
                DifferenceMeters = index == 0
                    ? null
                    : interval.Distance.Value - intervals[index - 1].Distance!.Value
            }).ToList();

            lapRows = rows;
            ApplyLapFilter();
            var longest = rows.Max(row => row.DistanceMeters);
            var shortest = rows.Min(row => row.DistanceMeters);
            analysisLabel.Text = $"Кругов: {rows.Count}    Самый длинный: {longest:N0} м    " +
                $"Самый короткий: {shortest:N0} м    Размах: {longest - shortest:N0} м";
            UpdateStatCards(rows);
            messageLabel.Text = "Для первого круга разница не рассчитывается: предыдущего круга нет.";
        }

        private void ApplyLapFilter()
        {
            var query = searchBox.Text.Trim();
            var filteredRows = string.IsNullOrEmpty(query)
                ? lapRows
                : lapRows.Where(row =>
                    row.IntervalNumber.ToString(CultureInfo.CurrentCulture).Contains(query, StringComparison.OrdinalIgnoreCase)
                    || row.Type.Contains(query, StringComparison.OrdinalIgnoreCase)
                    || row.DistanceMeters.ToString("N0", CultureInfo.CurrentCulture).Contains(query, StringComparison.OrdinalIgnoreCase)
                    || row.DifferenceMeters?.ToString("N0", CultureInfo.CurrentCulture).Contains(query, StringComparison.OrdinalIgnoreCase) == true)
                    .ToList();

            lapsGrid.DataSource = filteredRows.ToList();
            SetColumnHeader(nameof(LapDistanceRow.IntervalNumber), "№ круга");
            SetColumnHeader(nameof(LapDistanceRow.Type), "Тип интервала");
            SetColumnHeader(nameof(LapDistanceRow.DistanceMeters), "Дистанция, м", "N0");
            SetColumnHeader(nameof(LapDistanceRow.DifferenceMeters), "Разница с предыдущим, м", "+#,##0.##;-#,##0.##;0");
        }

        private void SetColumnHeader(string propertyName, string title, string? format = null)
        {
            if (lapsGrid.Columns[propertyName] is not { } column)
            {
                return;
            }

            column.HeaderText = title;
            if (format is not null)
            {
                column.DefaultCellStyle.Format = format;
            }
        }

        private void UpdateStatCards(List<LapDistanceRow> rows)
        {
            if (rows.Count == 0)
            {
                intervalCountValue.Text = "—";
                longestDistanceValue.Text = "—";
                shortestDistanceValue.Text = "—";
                distanceDifferenceValue.Text = "—";
                return;
            }

            var longest = rows.Max(row => row.DistanceMeters);
            var shortest = rows.Min(row => row.DistanceMeters);
            intervalCountValue.Text = rows.Count.ToString(CultureInfo.CurrentCulture);
            longestDistanceValue.Text = $"{longest:N0} м";
            shortestDistanceValue.Text = $"{shortest:N0} м";
            distanceDifferenceValue.Text = $"{longest - shortest:N0} м";
        }

        private sealed class LapDistanceRow
        {
            public int IntervalNumber { get; set; }
            public string Type { get; set; } = string.Empty;
            public double DistanceMeters { get; set; }
            public double? DifferenceMeters { get; set; }
        }
    }
}
