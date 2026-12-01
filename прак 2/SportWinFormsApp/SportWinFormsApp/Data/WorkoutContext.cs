using Microsoft.EntityFrameworkCore;
using SportWinFormsApp.Models.Database;

namespace SportWinFormsApp.Data;

public sealed class WorkoutContext : DbContext
{
    public WorkoutContext(DbContextOptions<WorkoutContext> options)
        : base(options)
    {
    }

    public DbSet<WorkoutRecord> Workouts => Set<WorkoutRecord>();

    public DbSet<LapRecord> Laps => Set<LapRecord>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<WorkoutRecord>()
            .HasMany(workout => workout.Laps)
            .WithOne(lap => lap.Workout)
            .HasForeignKey(lap => lap.WorkoutRecordId)
            .OnDelete(DeleteBehavior.Cascade);

        modelBuilder.Entity<WorkoutRecord>()
            .Property(workout => workout.SourceFileName)
            .HasMaxLength(260)
            .IsRequired();
    }
}
