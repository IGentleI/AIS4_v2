using Planeta.Model;
using Planeta.Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using Planeta.Logic;
namespace Planeta.View
{
    /// <summary>
    /// Консольное представление для работы с планетами
    /// Реализует интерфейс IPlanetView из Shared библиотеки
    /// </summary>
    public class ConsolePlanetView : IPlanetView
    {
        public void DisplayPlanets(IEnumerable<Planet> planets)
        {
            Console.WriteLine("=== СПИСОК ПЛАНЕТ ===");
            Console.WriteLine();

            var planetList = planets.ToList();
            if (!planetList.Any())
            {
                Console.WriteLine("Планеты не найдены");
                return;
            }

            Console.WriteLine($"{"ID",-5} {"Название",-15} {"Тип",-15} {"Масса",-10} {"Расстояние",-12} {"Атмосфера",-10}");
            Console.WriteLine(new string('-', 70));

            foreach (var planet in planetList)
            {
                Console.WriteLine($"{planet.Id,-5} {planet.Name,-15} {planet.PlanetType,-15} " +
                                $"{planet.Mass,-10:F2} {planet.DistanceFromSun,-12:F2} " +
                                $"{(planet.HasAtmosphere ? "Есть" : "Нет"),-10}");
            }

            Console.WriteLine();
            Console.WriteLine($"Всего планет: {planetList.Count}");
        }

        public void DisplayPlanet(Planet planet)
        {
            if (planet == null)
            {
                Console.WriteLine("Планета не найдена");
                return;
            }

            Console.WriteLine("=== ИНФОРМАЦИЯ О ПЛАНЕТЕ ===");
            Console.WriteLine($"ID: {planet.Id}");
            Console.WriteLine($"Название: {planet.Name}");
            Console.WriteLine($"Тип: {planet.PlanetType}");
            Console.WriteLine($"Масса: {planet.Mass:F2} × 10²⁴ кг");
            Console.WriteLine($"Расстояние от Солнца: {planet.DistanceFromSun:F2} млн км");
            Console.WriteLine($"Атмосфера: {(planet.HasAtmosphere ? "Присутствует" : "Отсутствует")}");
            Console.WriteLine();
        }

        public void ShowMessage(string message, MessageType messageType)
        {
            var originalColor = Console.ForegroundColor;

            switch (messageType)
            {
                case MessageType.Info:
                    Console.ForegroundColor = ConsoleColor.Cyan;
                    break;
                case MessageType.Success:
                    Console.ForegroundColor = ConsoleColor.Green;
                    break;
                case MessageType.Warning:
                    Console.ForegroundColor = ConsoleColor.Yellow;
                    break;
                case MessageType.Error:
                    Console.ForegroundColor = ConsoleColor.Red;
                    break;
            }

            Console.WriteLine($"[{DateTime.Now:HH:mm:ss}] {message}");
            Console.ForegroundColor = originalColor;
        }

        public void DisplayStatistics(PlanetStatistics statistics)
        {
            Console.WriteLine("=== СТАТИСТИКА ПЛАНЕТ ===");
            Console.WriteLine();
            Console.WriteLine($"Всего планет: {statistics.TotalPlanets}");
            Console.WriteLine($"Планет с атмосферой: {statistics.PlanetsWithAtmosphere}");
            Console.WriteLine($"Средняя масса: {statistics.AverageMass:F2} × 10²⁴ кг");
            Console.WriteLine($"Среднее расстояние: {statistics.AverageDistance:F2} млн км");
            Console.WriteLine();

            if (statistics.PlanetTypes.Any())
            {
                Console.WriteLine("Распределение по типам:");
                foreach (var kvp in statistics.PlanetTypes)
                {
                    Console.WriteLine($"  {kvp.Key}: {kvp.Value} планет");
                }
            }

            Console.WriteLine();
        }

        public void DisplayGroupedPlanets(Dictionary<string, List<Planet>> groupedPlanets)
        {
            Console.WriteLine("=== ПЛАНЕТЫ СГРУППИРОВАНЫ ПО ТИПУ ===");
            Console.WriteLine();

            if (!groupedPlanets.Any())
            {
                Console.WriteLine("Нет данных для группировки");
                return;
            }

            foreach (var group in groupedPlanets)
            {
                Console.WriteLine($"Тип: {group.Key} ({group.Value.Count} планет)");
                Console.WriteLine(new string('-', 40));

                foreach (var planet in group.Value)
                {
                    Console.WriteLine($"  {planet.Name} (ID: {planet.Id})");
                }

                Console.WriteLine();
            }
        }

        public void DisplayRepositoryInfo(RepositoryInfo info)
        {
            Console.WriteLine("=== ИНФОРМАЦИЯ О РЕПОЗИТОРИИ ===");
            Console.WriteLine();
            Console.WriteLine($"Тип репозитория: {info.RepositoryType}");
            Console.WriteLine($"Имя типа: {info.TypeName}");
            Console.WriteLine($"Полное имя: {info.FullName}");
            Console.WriteLine($"Доступность: {(info.IsAvailable ? "Доступен" : "Недоступен")}");
            Console.WriteLine();
        }

        public void ClearDisplay()
        {
            Console.Clear();
        }
    }
}