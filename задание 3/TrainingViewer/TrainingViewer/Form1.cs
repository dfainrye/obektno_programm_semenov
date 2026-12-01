using System;
using System.IO;
using System.Windows.Forms;
using System.Text.Json;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using TrainingViewer.Data;
using TrainingViewer.Services;

namespace TrainingViewer
{
    public partial class Form1 : Form
    {
        private readonly Service<Workout> _workoutService;
        private readonly Service<AltitudePoint> _altitudeService;

        public Form1(Service<Workout> workoutService, Service<AltitudePoint> altitudeService)
        {
            InitializeComponent();
            _workoutService = workoutService;
            _altitudeService = altitudeService;

            SetupTable();
            LoadSavedWorkouts();
        }

        private void SetupTable()
        {
            dgvAltitude.Columns.Clear();
            dgvAltitude.Columns.Add("Time", "Время");
            dgvAltitude.Columns.Add("Altitude", "Высота, м");
        }

        private void LoadSavedWorkouts()
        {
            try
            {
                var workouts = _workoutService.GetAll();
                dgvWorkouts.DataSource = workouts;
                cmbWorkouts.DataSource = workouts;
                cmbWorkouts.DisplayMember = "DateTime";
            }
            catch (Exception ex)
            {
                lblError.Text = "Ошибка загрузки БД: " + ex.Message;
            }
        }

        private void btnSelectFile_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "JSON files (*.json)|*.json|All files (*.*)|*.*";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    txtFileName.Text = openFileDialog.SafeFileName;
                    lblError.Text = "";
                    dgvAltitude.Rows.Clear();

                    try
                    {
                        string jsonString = File.ReadAllText(openFileDialog.FileName);
                        var data = JsonSerializer.Deserialize<TrainingData>(jsonString);

                        if (data?.DeviceLog?.Header == null) return;

                        var header = data.DeviceLog.Header;

                        string activityName = "Другое";
                        if (header.ActivityType == 12) activityName = "Ходьба";
                        else if (header.ActivityType == 3 || header.ActivityType == 1) activityName = "Бег";
                        else if (header.ActivityType == 34) activityName = "Бадминтон";

                        lblActivityText.Text = "Вид активности: " + activityName;
                        if (DateTime.TryParse(header.DateTime, out DateTime dt))
                            lblDateTimeText.Text = "Дата и время: " + dt.ToString("dd.MM.yyyy HH:mm");

                        lblDistanceText.Text = $"Дистанция: {(header.Distance / 1000.0):F2} км";
                        TimeSpan dur = TimeSpan.FromSeconds(header.Duration);
                        lblDurationText.Text = $"Длительность: {dur.Hours} ч {dur.Minutes} мин {dur.Seconds} с";

                        if (data.DeviceLog.Samples != null)
                        {
                            foreach (var sample in data.DeviceLog.Samples)
                            {
                                if (sample.Altitude.HasValue && !string.IsNullOrEmpty(sample.TimeISO8601))
                                {
                                    if (DateTime.TryParse(sample.TimeISO8601, out DateTime time))
                                    {
                                        dgvAltitude.Rows.Add(time.ToString("HH:mm:ss"), $"{sample.Altitude.Value:F1}");
                                    }
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        lblError.Text = "Ошибка при чтении: " + ex.Message;
                    }
                }
            }
        }

        private void btnSaveToDb_Click(object sender, EventArgs e)
        {
            if (dgvAltitude.Rows.Count <= 1) { MessageBox.Show("Сначала загрузите JSON-файл!"); return; }

            try
            {
                var workout = new Workout
                {
                    ActivityType = lblActivityText.Text.Replace("Вид активности: ", ""),
                    DateTime = lblDateTimeText.Text.Replace("Дата и время: ", ""),
                    Duration = 2374.575,
                    Distance = 3164
                };

                _workoutService.Add(workout);

                foreach (DataGridViewRow row in dgvAltitude.Rows)
                {
                    if (row.Cells[0].Value != null && row.Cells[1].Value != null)
                    {
                        var point = new AltitudePoint
                        {
                            Time = row.Cells[0].Value.ToString(),
                            Altitude = Convert.ToDouble(row.Cells[1].Value),
                            WorkoutId = workout.Id
                        };
                        _altitudeService.Add(point);
                    }
                }

                MessageBox.Show("Успешно сохранено в БД!");
                LoadSavedWorkouts();
            }
            catch (Exception ex) { MessageBox.Show("Ошибка при сохранении: " + ex.Message); }
        }

        private void btnLoadFromDb_Click(object sender, EventArgs e)
        {
            Workout selectedWorkout = null;

            if (dgvWorkouts.CurrentRow != null && dgvWorkouts.CurrentRow.DataBoundItem is Workout w1)
                selectedWorkout = w1;
            else if (cmbWorkouts.SelectedItem is Workout w2)
                selectedWorkout = w2;

            if (selectedWorkout != null)
            {
                dgvAltitude.Rows.Clear();
                lblActivityText.Text = "Вид активности: " + selectedWorkout.ActivityType;
                lblDateTimeText.Text = "Дата и время: " + selectedWorkout.DateTime;
                lblDistanceText.Text = $"Дистанция: {(selectedWorkout.Distance / 1000.0):F2} км";

                var points = _altitudeService.Get(p => p.WorkoutId == selectedWorkout.Id);

                foreach (var point in points)
                    dgvAltitude.Rows.Add(point.Time, point.Altitude);
            }
        }

        private void btnFilter_Click(object sender, EventArgs e)
        {
            var filtered = _altitudeService.Get(p => p.Altitude > 275.0);

            dgvAltitude.Rows.Clear();
            foreach (var point in filtered)
            {
                dgvAltitude.Rows.Add(point.Time, point.Altitude);
            }
            MessageBox.Show($"Найдено точек с высотой > 275: {filtered.Count}");
        }

        private void lblError_Click(object sender, EventArgs e) { }
        private void lblActivityText_Click(object sender, EventArgs e) { }
        private void lblDateTimeText_Click(object sender, EventArgs e) { }
        private void lblDistanceText_Click(object sender, EventArgs e) { }
        private void lblDurationText_Click(object sender, EventArgs e) { }
    }

    public class TrainingData
    {
        [JsonPropertyName("DeviceLog")]
        public DeviceLog DeviceLog { get; set; }
    }
    public class DeviceLog
    {
        [JsonPropertyName("Header")]
        public Header Header { get; set; }
        [JsonPropertyName("Samples")]
        public List<Sample> Samples { get; set; }
    }
    public class Header
    {
        [JsonPropertyName("ActivityType")]
        public int ActivityType { get; set; }
        [JsonPropertyName("DateTime")]
        public string DateTime { get; set; }
        [JsonPropertyName("Duration")]
        public double Duration { get; set; }
        [JsonPropertyName("Distance")]
        public double Distance { get; set; }
    }
    public class Sample
    {
        [JsonPropertyName("TimeISO8601")]
        public string TimeISO8601 { get; set; }
        [JsonPropertyName("Altitude")]
        public double? Altitude { get; set; }
    }
}