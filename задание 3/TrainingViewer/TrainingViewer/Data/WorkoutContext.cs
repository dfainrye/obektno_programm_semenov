using Microsoft.EntityFrameworkCore;

namespace TrainingViewer.Data
{
    public class Workout
    {
        public int Id { get; set; }
        public string ActivityType { get; set; }
        public string DateTime { get; set; }
        public double Duration { get; set; }
        public double Distance { get; set; }
    }

    public class AltitudePoint
    {
        public int Id { get; set; }
        public string Time { get; set; }
        public double Altitude { get; set; }
        public int WorkoutId { get; set; }
    }

    public class WorkoutContext : DbContext
    {
        // ВАЖНО: Только такой конструктор! Без пустого () { }
        public WorkoutContext(DbContextOptions<WorkoutContext> options) : base(options)
        {
        }

        public DbSet<Workout> Workouts { get; set; }
        public DbSet<AltitudePoint> AltitudePoints { get; set; }
    }
}