using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SportWinFormsApp.Data;
using SportWinFormsApp.Services;

namespace SportWinFormsApp
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();

            var dataDirectory = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "SportWinFormsApp");
            Directory.CreateDirectory(dataDirectory);
            var databasePath = Path.Combine(dataDirectory, "workouts.db");

            var services = new ServiceCollection();
            services.AddDbContext<WorkoutContext>(options =>
                options.UseSqlite($"Data Source={databasePath}"));
            services.AddTransient(typeof(Service<>));
            services.AddScoped<Form1>();

            using var serviceProvider = services.BuildServiceProvider();
            using var scope = serviceProvider.CreateScope();
            scope.ServiceProvider.GetRequiredService<WorkoutContext>().Database.EnsureCreated();
            var form = scope.ServiceProvider.GetRequiredService<Form1>();
            Application.Run(form);
        }
    }
}