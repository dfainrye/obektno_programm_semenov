using System.Globalization;
using System.Reflection;
using SportWinFormsApp.Attributes;
using SportWinFormsApp.Models.Database;
using SportWinFormsApp.Services;
using SportWinFormsApp.Services.Readers;

namespace SportWinFormsApp
{
    public partial class Form1 : Form
    {
        private readonly Service<WorkoutRecord>? _workoutService;
        private readonly Service<LapRecord>? _lapService;
        private readonly WorkoutReaderFactory _readerFactory = new();
        private readonly BindingSource gridBindingSource = new();
        private List<LapDistanceRow> lapRows = [];
        private WorkoutRecord? currentWorkout;
        private Button saveButton = null!;
        private ComboBox savedWorkoutsComboBox = null!;
        private ComboBox dataViewComboBox = null!;
        private Button viewSavedButton = null!;

        public Form1() : this(null, null)
        {
        }

        public Form1(Service<WorkoutRecord>? workoutService, Service<LapRecord>? lapService)
        {
            _workoutService = workoutService;
            _lapService = lapService;
            InitializeComponent();
            lapsGrid.AutoGenerateColumns = false;
            lapsGrid.DataSource = gridBindingSource;
            ConfigureGrid<LapDistanceRow>(lapsGrid);
            ConfigureToolbar();
            InitializeDataView();
            RefreshSavedWorkouts();
        }

        private void ConfigureToolbar()
        {
            saveButton = CreateToolbarButton("Сохранить в базу");
            savedWorkoutsComboBox = new ComboBox
            {
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Margin = new Padding(4, 2, 4, 2)
            };
            dataViewComboBox = new ComboBox
            {
                Dock = DockStyle.Fill,
                DropDownStyle = ComboBoxStyle.DropDownList,
                Margin = new Padding(4, 2, 4, 2)
            };
            dataViewComboBox.Items.AddRange(new object[]
            {
                "Круги из файла",
                "Тренировки из базы",
                "Круги из базы"
            });
            dataViewComboBox.SelectedIndex = 0;
            viewSavedButton = CreateToolbarButton("Открыть из базы");

            toolbarLayout.SuspendLayout();
            toolbarLayout.Controls.Clear();
            toolbarLayout.ColumnCount = 7;
            toolbarLayout.ColumnStyles.Clear();
            toolbarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 145F));
            toolbarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 112F));
            toolbarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190F));
            toolbarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 128F));
            toolbarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
            toolbarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 62F));
            toolbarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

            loadButton.Text = "Загрузить тренировку";
            loadButton.Dock = DockStyle.Fill;
            loadButton.Margin = new Padding(0, 0, 6, 0);
            searchLabel.Text = "Поиск:";
            searchLabel.Dock = DockStyle.Fill;
            searchLabel.Margin = new Padding(0);
            searchBox.Dock = DockStyle.Fill;
            searchBox.Margin = new Padding(0, 2, 0, 2);

            toolbarLayout.Controls.Add(loadButton, 0, 0);
            toolbarLayout.Controls.Add(saveButton, 1, 0);
            toolbarLayout.Controls.Add(savedWorkoutsComboBox, 2, 0);
            toolbarLayout.Controls.Add(viewSavedButton, 3, 0);
            toolbarLayout.Controls.Add(dataViewComboBox, 4, 0);
            toolbarLayout.Controls.Add(searchLabel, 5, 0);
            toolbarLayout.Controls.Add(searchBox, 6, 0);
            toolbarLayout.ResumeLayout(true);
        }

        private static Button CreateToolbarButton(string text)
        {
            return new Button
            {
                BackColor = Color.FromArgb(37, 99, 170),
                Cursor = Cursors.Hand,
                Dock = DockStyle.Fill,
                FlatStyle = FlatStyle.Flat,
                ForeColor = Color.White,
                Margin = new Padding(4, 0, 4, 0),
                Text = text,
                UseVisualStyleBackColor = false
            };
        }

        private void InitializeDataView()
        {
            openFileDialog1.Title = "Выберите файл тренировки";
            openFileDialog1.Filter = "Файлы тренировок (*.json;*.fit)|*.json;*.fit|Файлы JSON (*.json)|*.json|Файлы Garmin FIT (*.fit)|*.fit";
            loadButton.Click += LoadWorkoutButton_Click;
            saveButton.Click += SaveWorkoutButton_Click;
            viewSavedButton.Click += ViewSavedWorkoutButton_Click;
            searchBox.TextChanged += (_, _) => ApplyLapFilter();
            dataViewComboBox.SelectedIndexChanged += (_, _) => ApplyLapFilter();
            saveButton.Enabled = false;
        }

        private void LoadWorkoutButton_Click(object? sender, EventArgs e)
        {
            if (openFileDialog1.ShowDialog() != DialogResult.OK)
            {
                return;
            }

            currentWorkout = null;
            saveButton.Enabled = false;
            dataViewComboBox.SelectedIndex = 0;

            try
            {
                var fileName = openFileDialog1.FileName;
                var reader = _readerFactory.Create(fileName);
                var data = reader.Read(fileName);
                currentWorkout = data.Workout;

                var rows = data.Intervals.Select(interval => new LapDistanceRow
                {
                    IntervalNumber = interval.IntervalNumber,
                    Type = interval.Type,
                    DistanceMeters = interval.DistanceMeters,
                    DifferenceMeters = interval.DifferenceMeters
                }).ToList();

                fileNameLabel.Text = $"Файл: {currentWorkout.SourceFileName}";
                searchBox.Clear();
                ShowActivitySummary(currentWorkout.ActivityType, currentWorkout.ActivityDateTime,
                    currentWorkout.DurationSeconds, currentWorkout.DistanceMeters,
                    currentWorkout.Energy, currentWorkout.StepCount);
                DisplayLapAnalysis(rows);
                saveButton.Enabled = true;
            }
            catch (Exception exception)
            {
                gridBindingSource.DataSource = null;
                lapRows = [];
                UpdateStatCards([]);
                summaryLabel.Text = "Не удалось прочитать данные тренировки.";
                analysisLabel.Text = string.Empty;
                messageLabel.Text = $"Ошибка: {exception.Message}";
            }
        }

        private void ShowActivitySummary(int? activityType, string? activityDateTime,
            double? durationSeconds, double? distanceMeters, double? energy, int? stepCount)
        {
            var activityName = activityType switch
            {
                2 => "Велоспорт",
                3 => "Бег",
                12 => "Ходьба",
                34 => "Бадминтон",
                null => "Не указан",
                _ => $"Тип {activityType}"
            };
            var date = DateTimeOffset.TryParse(activityDateTime, CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out var parsedDate)
                ? parsedDate.ToString("dd.MM.yyyy HH:mm", CultureInfo.CurrentCulture)
                : activityDateTime ?? "Не указана";
            var duration = durationSeconds.HasValue
                ? TimeSpan.FromSeconds(durationSeconds.Value).ToString("hh\\:mm\\:ss")
                : "Не указана";
            var distance = distanceMeters.HasValue
                ? $"{distanceMeters.Value:N0} м ({distanceMeters.Value / 1000:N2} км)"
                : "Не указана";
            var additionalInfo = new List<string>();
            if (energy.HasValue)
            {
                additionalInfo.Add($"Энергия: {energy.Value:N0}");
            }
            if (stepCount.HasValue)
            {
                additionalInfo.Add($"Шаги: {stepCount.Value:N0}");
            }

            var extra = additionalInfo.Count > 0
                ? $"{Environment.NewLine}{string.Join("    ", additionalInfo)}"
                : string.Empty;
            summaryLabel.Text = $"Активность: {activityName}    Дата: {date}{Environment.NewLine}" +
                $"Продолжительность: {duration}    Дистанция: {distance}{extra}";
        }

        private void DisplayLapAnalysis(List<LapDistanceRow> rows)
        {
            lapRows = rows;
            ApplyLapFilter();

            if (rows.Count == 0)
            {
                analysisLabel.Text = string.Empty;
                UpdateStatCards([]);
                messageLabel.Text = "В тренировке нет кругов с доступной дистанцией.";
                return;
            }

            var longest = rows.Max(row => row.DistanceMeters);
            var shortest = rows.Min(row => row.DistanceMeters);
            analysisLabel.Text = $"Кругов: {rows.Count}    Самый длинный: {longest:N0} м    " +
                $"Самый короткий: {shortest:N0} м    Размах: {longest - shortest:N0} м";
            UpdateStatCards(rows);
            messageLabel.Text = "Данные кругов загружены.";
        }

        private void ApplyLapFilter()
        {
            if (dataViewComboBox.SelectedIndex == 1)
            {
                ApplyWorkoutFilter();
                return;
            }

            if (dataViewComboBox.SelectedIndex == 2)
            {
                ApplyDatabaseLapFilter();
                return;
            }

            var query = searchBox.Text.Trim();
            var filteredRows = string.IsNullOrEmpty(query)
                ? lapRows
                : lapRows.Where(row =>
                    row.IntervalNumber.ToString(CultureInfo.CurrentCulture).Contains(query, StringComparison.OrdinalIgnoreCase)
                    || row.Type.Contains(query, StringComparison.OrdinalIgnoreCase)
                    || row.DistanceMeters.ToString("N0", CultureInfo.CurrentCulture).Contains(query, StringComparison.OrdinalIgnoreCase)
                    || row.DifferenceMeters?.ToString("N0", CultureInfo.CurrentCulture).Contains(query, StringComparison.OrdinalIgnoreCase) == true)
                    .ToList();

            BindGrid(filteredRows.ToList());
        }

        private void ApplyWorkoutFilter()
        {
            if (_workoutService is null)
            {
                gridBindingSource.DataSource = null;
                return;
            }

            var query = searchBox.Text.Trim();
            var workouts = string.IsNullOrWhiteSpace(query)
                ? _workoutService.GetAll()
                : _workoutService.Get(workout =>
                    workout.SourceFileName.Contains(query, StringComparison.OrdinalIgnoreCase)
                    || (double.TryParse(query, NumberStyles.Number, CultureInfo.CurrentCulture, out var distance)
                        && workout.DistanceMeters >= distance));

            BindGrid(workouts.OrderByDescending(workout => workout.Id).ToList());
        }

        private void ApplyDatabaseLapFilter()
        {
            if (_lapService is null)
            {
                gridBindingSource.DataSource = null;
                return;
            }

            var query = searchBox.Text.Trim();
            var laps = string.IsNullOrWhiteSpace(query)
                ? _lapService.GetAll()
                : _lapService.Get(lap =>
                    lap.Type.Contains(query, StringComparison.OrdinalIgnoreCase)
                    || (double.TryParse(query, NumberStyles.Number, CultureInfo.CurrentCulture, out var distance)
                        && lap.DistanceMeters >= distance));

            BindGrid(laps
                .OrderBy(lap => lap.WorkoutRecordId)
                .ThenBy(lap => lap.IntervalNumber)
                .ToList());
        }

        private void BindGrid<T>(List<T> rows)
        {
            ConfigureGrid<T>(lapsGrid);
            gridBindingSource.DataSource = rows;
        }

        private void ConfigureGrid<T>(DataGridView grid)
        {
            grid.Columns.Clear();

            foreach (var property in typeof(T).GetProperties())
            {
                var title = property.GetCustomAttribute<ColumnTitleAttribute>();
                var width = property.GetCustomAttribute<ColumnWidthAttribute>();
                var visible = property.GetCustomAttribute<ColumnVisibleAttribute>();
                var column = new DataGridViewTextBoxColumn
                {
                    DataPropertyName = property.Name,
                    HeaderText = title?.Value ?? property.Name,
                    Name = property.Name,
                    Visible = visible?.Value ?? true
                };

                if (width is not null)
                {
                    column.Width = width.Value;
                }

                grid.Columns.Add(column);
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

        private void SaveWorkoutButton_Click(object? sender, EventArgs e)
        {
            if (currentWorkout is null || _workoutService is null)
            {
                return;
            }

            try
            {
                _workoutService.Add(currentWorkout);
                saveButton.Enabled = false;
                RefreshSavedWorkouts(currentWorkout.Id);
                messageLabel.Text = $"Тренировка сохранена в базу данных (ID {currentWorkout.Id}).";
            }
            catch (Exception exception)
            {
                messageLabel.Text = $"Не удалось сохранить тренировку: {exception.Message}";
            }
        }

        private void RefreshSavedWorkouts(int? selectedId = null)
        {
            if (_workoutService is null)
            {
                return;
            }

            try
            {
                var items = _workoutService.GetAll()
                    .Select(workout => new SavedWorkoutOption(workout.Id, GetWorkoutDisplayName(workout)))
                    .ToList();

                savedWorkoutsComboBox.DataSource = null;
                savedWorkoutsComboBox.DisplayMember = nameof(SavedWorkoutOption.DisplayName);
                savedWorkoutsComboBox.ValueMember = nameof(SavedWorkoutOption.Id);
                savedWorkoutsComboBox.DataSource = items;
                viewSavedButton.Enabled = items.Count > 0;

                if (selectedId.HasValue)
                {
                    savedWorkoutsComboBox.SelectedValue = selectedId.Value;
                }
            }
            catch (Exception exception)
            {
                viewSavedButton.Enabled = false;
                messageLabel.Text = $"Не удалось загрузить список тренировок: {exception.Message}";
            }
        }

        private static string GetWorkoutDisplayName(WorkoutRecord workout)
        {
            var activity = workout.ActivityType switch
            {
                3 => "Бег",
                12 => "Ходьба",
                34 => "Бадминтон",
                null => "Активность",
                _ => $"Тип {workout.ActivityType}"
            };
            var date = DateTimeOffset.TryParse(workout.ActivityDateTime, CultureInfo.InvariantCulture,
                    DateTimeStyles.None, out var parsedDate)
                ? parsedDate.ToString("dd.MM.yyyy HH:mm", CultureInfo.CurrentCulture)
                : "дата не указана";
            return $"{workout.Id}: {activity}, {date}, {workout.DistanceMeters:N0} м";
        }

        private void ViewSavedWorkoutButton_Click(object? sender, EventArgs e)
        {
            if (_workoutService is null || savedWorkoutsComboBox.SelectedValue is not int workoutId)
            {
                return;
            }

            try
            {
                var workout = _workoutService.GetById(workoutId);
                if (workout is null)
                {
                    messageLabel.Text = "Выбранная тренировка не найдена в базе данных.";
                    RefreshSavedWorkouts();
                    return;
                }

                currentWorkout = null;
                saveButton.Enabled = false;
                fileNameLabel.Text = $"База данных: {workout.SourceFileName} (ID {workout.Id})";
                dataViewComboBox.SelectedIndex = 0;
                searchBox.Clear();
                ShowActivitySummary(workout.ActivityType, workout.ActivityDateTime, workout.DurationSeconds,
                    workout.DistanceMeters, workout.Energy, workout.StepCount);
                var rows = (_lapService?.Get(lap => lap.WorkoutRecordId == workout.Id) ?? [])
                    .OrderBy(lap => lap.IntervalNumber)
                    .Select(lap => new LapDistanceRow
                    {
                        IntervalNumber = lap.IntervalNumber,
                        Type = lap.Type,
                        DistanceMeters = lap.DistanceMeters,
                        DifferenceMeters = lap.DifferenceMeters
                    })
                    .ToList();
                DisplayLapAnalysis(rows);
            }
            catch (Exception exception)
            {
                messageLabel.Text = $"Не удалось открыть тренировку: {exception.Message}";
            }
        }

        private sealed class LapDistanceRow
        {
            [ColumnTitle("№ круга"), ColumnWidth(90)]
            public int IntervalNumber { get; set; }

            [ColumnTitle("Тип интервала"), ColumnWidth(140)]
            public string Type { get; set; } = string.Empty;

            [ColumnTitle("Расстояние, м"), ColumnWidth(130)]
            public double DistanceMeters { get; set; }

            [ColumnTitle("Разница с предыдущим, м"), ColumnWidth(180)]
            public double? DifferenceMeters { get; set; }
        }

        private sealed record SavedWorkoutOption(int Id, string DisplayName);
    }
}
