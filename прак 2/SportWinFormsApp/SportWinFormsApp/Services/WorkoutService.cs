using Microsoft.EntityFrameworkCore;
using SportWinFormsApp.Data;
using SportWinFormsApp.Models.Database;

namespace SportWinFormsApp.Services;

public sealed class WorkoutService
{
    private readonly WorkoutContext _context;

    public WorkoutService(WorkoutContext context)
    {
        _context = context;
    }

    public void Save(WorkoutRecord workout)
    {
        _context.Workouts.Add(workout);
        _context.SaveChanges();
    }

    public List<WorkoutRecord> GetAll()
    {
        return _context.Workouts
            .AsNoTracking()
            .OrderByDescending(workout => workout.Id)
            .ToList();
    }

    public WorkoutRecord? GetById(int id)
    {
        return _context.Workouts
            .AsNoTracking()
            .Include(workout => workout.Laps)
            .SingleOrDefault(workout => workout.Id == id);
    }
}
