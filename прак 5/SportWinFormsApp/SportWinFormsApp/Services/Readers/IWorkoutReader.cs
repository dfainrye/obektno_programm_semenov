using SportWinFormsApp.Models.Reading;

namespace SportWinFormsApp.Services.Readers;

public interface IWorkoutReader
{
    WorkoutData Read(string fileName);
}
