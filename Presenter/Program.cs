using System;
using DataAccessLayer;
using Planeta.Logic;
using Planeta.Model;
using Planeta.Presenter;
using Planeta.Shared;
using Planeta.View;

namespace Planeta
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== Система управления планетами ===");
            Console.WriteLine("Инициализация компонентов...");

            try
            {
                // 1. Инициализация зависимостей
                IRepository<Planet> repository = new DapperRepository<Planet>(GetConnectionString());
                IPlanetLogic planetLogic = new PlanetLogic(repository);
                IPlanetService planetService = new PlanetService(repository, planetLogic);

                // 2. Создание View
                IPlanetView view = new ConsolePlanetView();

                // 3. Создание Presenter с инъекцией зависимостей
                using (var presenter = new PlanetPresenter(view, planetLogic, planetService))
                {
                    Console.WriteLine("Система готова к работе!");
                    Console.WriteLine();

                    // 4. Демонстрация работы системы
                    DemoSystem(presenter);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Критическая ошибка: {ex.Message}");
                Console.WriteLine(ex.StackTrace);
            }

            Console.WriteLine();
            Console.WriteLine("Нажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        private static string GetConnectionString()
        {
            // В реальном приложении это должно браться из конфигурации
            return "Server=localhost;Database=PlanetDB;Trusted_Connection=True;";
        }

        private static void DemoSystem(IPlanetPresenter presenter)
        {
            // Демонстрационные операции
            presenter.LoadAllPlanets();
            Console.WriteLine();

            presenter.LoadStatistics();
            Console.WriteLine();

            presenter.GroupPlanetsByType();
            Console.WriteLine();

            presenter.LoadRepositoryInfo();
            Console.WriteLine();

            // Поиск планет
            presenter.SearchPlanets("Земля");
            Console.WriteLine();

            // Фильтрация планет
            presenter.FilterPlanetsWithAtmosphere(50, 500);
            Console.WriteLine();

            // Создание тестовой планеты
            Console.WriteLine("Создание тестовой планеты...");
            presenter.CreatePlanet("Тестовая планета", 5.97m, 149.6m, true, "Terrestrial");
            Console.WriteLine();

            presenter.LoadAllPlanets();
        }
    }
}