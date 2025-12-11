using System;

namespace Planeta.Shared
{
    /// <summary>
    /// Интерфейс презентера для управления логикой отображения планет
    /// Наследует IDisposable для корректного освобождения ресурсов
    /// </summary>
    public interface IPlanetPresenter : IDisposable
    {
        /// <summary>
        /// Загружает и отображает все планеты
        /// </summary>
        void LoadAllPlanets();

        /// <summary>
        /// Загружает и отображает планету по ID
        /// </summary>
        void LoadPlanet(int id);

        /// <summary>
        /// Создает новую планету
        /// </summary>
        void CreatePlanet(string name, decimal mass, decimal distance,
                         bool hasAtmosphere, string planetType);

        /// <summary>
        /// Обновляет существующую планету
        /// </summary>
        void UpdatePlanet(int id, string name, decimal mass, decimal distance,
                         bool hasAtmosphere, string planetType);

        /// <summary>
        /// Частично обновляет планету
        /// </summary>
        void UpdatePlanetPartial(int id, string name, decimal? mass, decimal? distance,
                                bool? hasAtmosphere, string planetType);

        /// <summary>
        /// Удаляет планету
        /// </summary>
        void DeletePlanet(int id);

        /// <summary>
        /// Ищет планеты по имени
        /// </summary>
        void SearchPlanets(string searchTerm);

        /// <summary>
        /// Загружает статистику планет
        /// </summary>
        void LoadStatistics();

        /// <summary>
        /// Группирует планеты по типу
        /// </summary>
        void GroupPlanetsByType();

        /// <summary>
        /// Фильтрует планеты с атмосферой в диапазоне расстояний
        /// </summary>
        void FilterPlanetsWithAtmosphere(decimal minDistance, decimal maxDistance);

        /// <summary>
        /// Загружает информацию о репозитории
        /// </summary>
        void LoadRepositoryInfo();
    }
}