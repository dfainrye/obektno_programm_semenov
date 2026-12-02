namespace SportWinFormsApp.Services.Readers;

public sealed class WorkoutReaderFactory
{
    public IWorkoutReader Create(string fileName)
    {
        return Path.GetExtension(fileName).ToLowerInvariant() switch
        {
            ".json" => new JsonReader(),
            ".fit" => new FitReader(),
            _ => throw new NotSupportedException("Формат файла не поддерживается.")
        };
    }
}
