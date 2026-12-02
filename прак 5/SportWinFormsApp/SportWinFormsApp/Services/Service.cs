using Microsoft.EntityFrameworkCore;
using SportWinFormsApp.Data;

namespace SportWinFormsApp.Services;

public sealed class Service<T> where T : class
{
    private readonly WorkoutContext _context;

    public Service(WorkoutContext context)
    {
        _context = context;
    }

    public List<T> GetAll()
    {
        return _context.Set<T>()
            .AsNoTracking()
            .ToList();
    }

    public T? GetById(int id)
    {
        return _context.Set<T>()
            .AsNoTracking()
            .FirstOrDefault(entity => EF.Property<int>(entity, "Id") == id);
    }

    public List<T> Get(Predicate<T> predicate)
    {
        return _context.Set<T>()
            .AsNoTracking()
            .ToList()
            .FindAll(predicate);
    }

    public void Add(T entity)
    {
        _context.Set<T>().Add(entity);
        _context.SaveChanges();
    }
}
