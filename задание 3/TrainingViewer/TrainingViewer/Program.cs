using System;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using TrainingViewer.Data;
using TrainingViewer.Services;

namespace TrainingViewer
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            var services = new ServiceCollection();

            services.AddDbContext<WorkoutContext>(options =>
                options.UseSqlite("Data Source=workouts.db"));

            // Регистрируем обобщенный сервис
            services.AddTransient(typeof(Service<>));
            services.AddTransient<Form1>();

            var serviceProvider = services.BuildServiceProvider();

            try
            {
                var form = serviceProvider.GetRequiredService<Form1>();
                System.Windows.Forms.Application.Run(form);
            }
            finally
            {
                if (serviceProvider is IDisposable disposable)
                {
                    disposable.Dispose();
                }
            }
        }
    }
}