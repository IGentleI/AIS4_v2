using Planeta.Model;
using System;
using System.Collections.Generic;

namespace Planeta.Logic
{
    /// <summary>
    /// Определяет контракт для бизнес-логики работы с планетами
    /// Реализует принцип разделения интерфейсов (Interface Segregation) - предоставляет только необходимые методы
    /// Содержит полный набор операций для управления планетарными данными
    /// </summary>
    public interface IPlanetLogic
    {
        // События для уведомления презентера
        event EventHandler<PlanetEventArgs> PlanetCreated;
        event EventHandler<PlanetEventArgs> PlanetUpdated;
        event EventHandler<PlanetDeletedEventArgs> PlanetDeleted;
        event EventHandler<PlanetsLoadedEventArgs> PlanetsLoaded;
        event EventHandler<PlanetOperationFailedEventArgs> OperationFailed;

        /// <summary>
        /// Создает новую планету с указанными параметрами и сохраняет в репозитории
        /// </summary>
        Planet CreatePlanet(string name, decimal mass, decimal distance, bool hasAtmosphere, string planetType);

        /// <summary>
        /// Удаляет планету по указанному идентификатору
        /// </summary>
        bool DeletePlanet(int id);

        /// <summary>
        /// Получает планету по уникальному идентификатору
        /// </summary>
        Planet GetPlanet(int id);

        /// <summary>
        /// Возвращает полную коллекцию всех планет в системе
        /// </summary>
        IEnumerable<Planet> GetAllPlanets();

        /// <summary>
        /// Полностью обновляет данные планеты по идентификатору
        /// </summary>
        bool UpdatePlanet(int id, string name, decimal mass, decimal distance, bool hasAtmosphere, string planetType);

        /// <summary>
        /// Частично обновляет данные планеты, изменяя только указанные поля
        /// </summary>
        bool UpdatePlanetPartial(int id, string name, decimal? mass, decimal? distance, bool? hasAtmosphere, string planetType);

        /// <summary>
        /// Группирует планеты по их типу для аналитических целей
        /// </summary>
        Dictionary<string, List<Planet>> GroupPlanetsByType();

        /// <summary>
        /// Фильтрует планеты с атмосферой в заданном диапазоне расстояний от Солнца
        /// </summary>
        IEnumerable<Planet> GetPlanetsWithAtmosphereInRange(decimal minDistance, decimal maxDistance);

        /// <summary>
        /// Выполняет нечеткий поиск планет по названию (регистронезависимый)
        /// </summary>
        IEnumerable<Planet> SearchPlanetsByName(string searchTerm);

        /// <summary>
        /// Вычисляет комплексную статистику по всем планетам системы
        /// </summary>
        PlanetStatistics GetPlanetStatistics();

        /// <summary>
        /// Получает диагностическую информацию о используемом репозитории данных
        /// </summary>
        RepositoryInfo GetRepositoryInfo();
    }
}

/// <summary>
/// Аргументы события для операций с планетой
/// </summary>
public class PlanetEventArgs : EventArgs
{
    public Planet Planet { get; }
    public PlanetEventArgs(Planet planet) => Planet = planet;
}

/// <summary>
/// Аргументы события для удаления планеты
/// </summary>
public class PlanetDeletedEventArgs : EventArgs
{
    public int PlanetId { get; }
    public PlanetDeletedEventArgs(int planetId) => PlanetId = planetId;
}

/// <summary>
/// Аргументы события для загрузки планет
/// </summary>
public class PlanetsLoadedEventArgs : EventArgs
{
    public IEnumerable<Planet> Planets { get; }
    public PlanetsLoadedEventArgs(IEnumerable<Planet> planets) => Planets = planets;
}

/// <summary>
/// Аргументы события при ошибке операции
/// </summary>
public class PlanetOperationFailedEventArgs : EventArgs
{
    public string OperationName { get; }
    public string ErrorMessage { get; }

    public PlanetOperationFailedEventArgs(string operationName, string errorMessage)
    {
        OperationName = operationName;
        ErrorMessage = errorMessage;
    }
}