using System;
using System.Linq;
using Ninject;
using Planeta.DIModule;
using Planeta.Logic;
using Planeta.Model;

namespace Planeta.ConsoleApp
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("=== SOLID Planets Application ===");
            Console.WriteLine("Инициализация DI контейнера...");

            try
            {
                // Создание контейнера Ninject
                IKernel ninjectKernel = new StandardKernel(new NinjectConfigModule());

                // Получение экземпляра бизнес-логики через DI-контейнер
                var planetLogic = ninjectKernel.Get<PlanetLogic>();
                var planetService = ninjectKernel.Get<IPlanetService>();

                Console.WriteLine("DI контейнер успешно инициализирован!");

                // Демонстрация работы
                DemonstrateSOLIDPrinciples(planetLogic, planetService);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка инициализации: {ex.Message}");
                Console.WriteLine($"Детали: {ex.InnerException?.Message}");
            }

            Console.WriteLine("\nНажмите любую клавишу для выхода...");
            Console.ReadKey();
        }

        static void DemonstrateSOLIDPrinciples(PlanetLogic planetLogic, IPlanetService planetService)
        {
            Console.WriteLine("\n--- Демонстрация SOLID принципов ---");

            // 1. Принцип единственной ответственности (S)
            Console.WriteLine("\n1. Принцип единственной ответственности:");
            Console.WriteLine($"   PlanetLogic отвечает только за бизнес-логику");
            Console.WriteLine($"   IRepository отвечает только за доступ к данным");

            // 2. Принцип открытости/закрытости (O)
            Console.WriteLine("\n2. Принцип открытости/закрытости:");
            Console.WriteLine($"   Можно легко добавить новый репозиторий без изменения PlanetLogic");

            // 3. Принцип подстановки Барбары Лисков (L)
            Console.WriteLine("\n3. Принцип подстановки Лисков:");
            var repoInfo = planetLogic.GetRepositoryInfo();
            Console.WriteLine($"   Используется репозиторий: {repoInfo.TypeName}");
            Console.WriteLine($"   Любой IRepository<Planet> взаимозаменяем");

            // 4. Принцип разделения интерфейсов (I)
            Console.WriteLine("\n4. Принцип разделения интерфейсов:");
            Console.WriteLine($"   IPlanetService содержит только методы для клиентов");
            Console.WriteLine($"   Клиенты не зависят от ненужных методов");

            // 5. Принцип инверсии зависимостей (D)
            Console.WriteLine("\n5. Принцип инверсии зависимостей:");
            Console.WriteLine($"   Зависимости внедряются через конструктор");
            Console.WriteLine($"   Зависимость от абстракций (IRepository), а не от реализаций");

            // Демонстрация работы с данными
            try
            {
                Console.WriteLine("\n--- Работа с данными ---");

                // Получение всех планет
                var allPlanets = planetService.GetAllPlanets();
                Console.WriteLine($"Количество планет в базе: {allPlanets.Count()}");

                // Поиск планет
                var earthPlanets = planetService.SearchPlanetsByName("earth");
                Console.WriteLine($"Найдено планет с 'earth' в названии: {earthPlanets.Count()}");

                // Статистика
                var statistics = planetLogic.GetPlanetStatistics();
                Console.WriteLine($"Статистика: {statistics.TotalPlanets} планет, " +
                                $"{statistics.PlanetsWithAtmosphere} с атмосферой");

                // Информация о репозитории
                Console.WriteLine($"\nИнформация о репозитории:");
                Console.WriteLine($"   Тип: {repoInfo.TypeName}");
                Console.WriteLine($"   Доступен: {repoInfo.IsAvailable}");
                Console.WriteLine($"   Тип репозитория: {repoInfo.RepositoryType}");

            }
            catch (Exception ex)
            {
                Console.WriteLine($"Ошибка при работе с данными: {ex.Message}");
            }
        }
    }
}