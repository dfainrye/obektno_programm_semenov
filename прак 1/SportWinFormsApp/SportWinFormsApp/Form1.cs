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
            openFileDialog1.Filter = "Файлы JSON (*.json)|*.json|Все файлы (*.*)|*.*";
            loadButton.Click += открытьФайлToolStripMenuItem_Click;
            searchBox.TextChanged += (_, _) => ApplyLapFilter();
        }

        private void открытьФайлToolStripMenuItem_Click(object? sender, EventArgs e)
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
                summaryLabel.Text = "Общая информация о тренировке отсутствует.";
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
                : header.DateTime ?? "не указана";
            var duration = header.Duration.HasValue
                ? TimeSpan.FromSeconds(header.Duration.Value).ToString("hh\\:mm\\:ss")
                : "не указана";
            var distance = header.Distance.HasValue
                ? $"{header.Distance.Value:N0} м ({header.Distance.Value / 1000:N2} км)"
                : "не указана";

            summaryLabel.Text = $"Активность: {activityType}    Дата: {date}{Environment.NewLine}Продолжительность: {duration}    Дистанция: {distance}";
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
                messageLabel.Text = "В выбранной тренировке нет данных о дистанции по кругам.";
                return;
            }

            var rows = intervals.Select((interval, index) => new LapDistanceRow
            {
                IntervalNumber = index + 1,
                Type = interval.Type == "Autolap" ? "Автокруг" : "Круг",
                DistanceMeters = interval.Distance!.Value,
                DifferenceMeters = index == 0
                    ? null
                    : interval.Distance.Value - intervals[index - 1].Distance!.Value
            }).ToList();

            lapRows = rows;
            ApplyLapFilter();
            var longest = rows.Max(row => row.DistanceMeters);
            var shortest = rows.Min(row => row.DistanceMeters);
            analysisLabel.Text = $"Интервалов: {rows.Count}    Наибольшая дистанция: {longest:N0} м    Наименьшая: {shortest:N0} м    Разница: {longest - shortest:N0} м";
            UpdateStatCards(rows);
            messageLabel.Text = "Отображены круги и автокруги; изменение рассчитано относительно предыдущего интервала.";
        }

        private void ApplyLapFilter()
        {
            var query = searchBox.Text.Trim();
            var filteredRows = string.IsNullOrEmpty(query)
                ? lapRows
                : lapRows.Where(row => row.IntervalNumber.ToString(CultureInfo.CurrentCulture).Contains(query, StringComparison.OrdinalIgnoreCase)
                    || row.Type.Contains(query, StringComparison.OrdinalIgnoreCase)
                    || row.DistanceMeters.ToString("N0", CultureInfo.CurrentCulture).Contains(query, StringComparison.OrdinalIgnoreCase))
                    .ToList();

            lapsGrid.DataSource = filteredRows.ToList();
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
