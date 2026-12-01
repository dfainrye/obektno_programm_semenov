using System;
using System.Collections.Generic;
using System.Linq;
using TrainingViewer.Data;

namespace TrainingViewer.Services
{
    // Обобщенный сервис, где T - это любой класс (таблица в БД)
    public class Service<T> where T : class
    {
        private readonly WorkoutContext _context;

        public Service(WorkoutContext context)
        {
            _context = context;
        }

        // Получить все записи
        public List<T> GetAll()
        {
            return _context.Set<T>().ToList();
        }

        // Получить по ID
        public T GetById(int id)
        {
            return _context.Set<T>().Find(id);
        }

        // Добавить запись
        public void Add(T entity)
        {
            _context.Set<T>().Add(entity);
            _context.SaveChanges();
        }

        // ФИЛЬТРАЦИЯ (Главное требование 3-й практики)
        public List<T> Get(Predicate<T> predicate)
        {
            return _context.Set<T>().ToList().FindAll(predicate);
        }
    }
}