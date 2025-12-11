using Planeta.Logic;
using System;
using System.Linq;
using Planeta.Shared;
namespace Planeta.Presenter
{
    /// <summary>
    /// Презентер для управления отображением планет
    /// Связывает View с Business Logic, обрабатывает события и обновляет View
    /// Реализует IDisposable для корректного освобождения ресурсов
    /// </summary>
    public class PlanetPresenter : IPlanetPresenter
    {
        private readonly IPlanetView _view;
        private readonly IPlanetLogic _planetLogic;
        private readonly IPlanetService _planetService;
        private bool _disposed = false;

        public PlanetPresenter(IPlanetView view, IPlanetLogic planetLogic, IPlanetService planetService)
        {
            _view = view ?? throw new ArgumentNullException(nameof(view));
            _planetLogic = planetLogic ?? throw new ArgumentNullException(nameof(planetLogic));
            _planetService = planetService ?? throw new ArgumentNullException(nameof(planetService));

            // Подписываемся на события бизнес-логики
            SubscribeToEvents();
        }

        private void SubscribeToEvents()
        {
            if (_planetLogic is PlanetLogic logic)
            {
                logic.PlanetCreated += OnPlanetCreated;
                logic.PlanetUpdated += OnPlanetUpdated;
                logic.PlanetDeleted += OnPlanetDeleted;
                logic.PlanetsLoaded += OnPlanetsLoaded;
                logic.OperationFailed += OnOperationFailed;
            }
        }

        public void LoadAllPlanets()
        {
            try
            {
                _view.ShowMessage("Загрузка планет...", MessageType.Info);
                var planets = _planetLogic.GetAllPlanets();
                _view.DisplayPlanets(planets);
            }
            catch (Exception ex)
            {
                _view.ShowMessage($"Ошибка при загрузке планет: {ex.Message}", MessageType.Error);
            }
        }

        public void LoadPlanet(int id)
        {
            try
            {
                var planet = _planetLogic.GetPlanet(id);
                if (planet != null)
                {
                    _view.DisplayPlanet(planet);
                }
                else
                {
                    _view.ShowMessage($"Планета с ID {id} не найдена", MessageType.Warning);
                }
            }
            catch (Exception ex)
            {
                _view.ShowMessage($"Ошибка при загрузке планеты: {ex.Message}", MessageType.Error);
            }
        }

        public void CreatePlanet(string name, decimal mass, decimal distance,
                               bool hasAtmosphere, string planetType)
        {
            try
            {
                _view.ShowMessage("Создание планеты...", MessageType.Info);
                var planet = _planetLogic.CreatePlanet(name, mass, distance, hasAtmosphere, planetType);
                _view.ShowMessage($"Планета '{planet.Name}' успешно создана", MessageType.Success);
            }
            catch (Exception ex)
            {
                _view.ShowMessage($"Ошибка при создании планеты: {ex.Message}", MessageType.Error);
            }
        }

        public void UpdatePlanet(int id, string name, decimal mass, decimal distance,
                               bool hasAtmosphere, string planetType)
        {
            try
            {
                var result = _planetLogic.UpdatePlanet(id, name, mass, distance, hasAtmosphere, planetType);
                if (result)
                {
                    _view.ShowMessage($"Планета с ID {id} успешно обновлена", MessageType.Success);
                }
                else
                {
                    _view.ShowMessage($"Планета с ID {id} не найдена", MessageType.Warning);
                }
            }
            catch (Exception ex)
            {
                _view.ShowMessage($"Ошибка при обновлении планеты: {ex.Message}", MessageType.Error);
            }
        }

        public void UpdatePlanetPartial(int id, string name, decimal? mass, decimal? distance,
                                      bool? hasAtmosphere, string planetType)
        {
            try
            {
                var result = _planetLogic.UpdatePlanetPartial(id, name, mass, distance, hasAtmosphere, planetType);
                if (result)
                {
                    _view.ShowMessage($"Планета с ID {id} частично обновлена", MessageType.Success);
                }
                else
                {
                    _view.ShowMessage($"Планета с ID {id} не найдена", MessageType.Warning);
                }
            }
            catch (Exception ex)
            {
                _view.ShowMessage($"Ошибка при обновлении планеты: {ex.Message}", MessageType.Error);
            }
        }

        public void DeletePlanet(int id)
        {
            try
            {
                var result = _planetLogic.DeletePlanet(id);
                if (result)
                {
                    _view.ShowMessage($"Планета с ID {id} успешно удалена", MessageType.Success);
                }
                else
                {
                    _view.ShowMessage($"Планета с ID {id} не найдена", MessageType.Warning);
                }
            }
            catch (Exception ex)
            {
                _view.ShowMessage($"Ошибка при удалении планеты: {ex.Message}", MessageType.Error);
            }
        }

        public void SearchPlanets(string searchTerm)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(searchTerm))
                {
                    _view.ShowMessage("Введите текст для поиска", MessageType.Warning);
                    return;
                }

                var planets = _planetLogic.SearchPlanetsByName(searchTerm);
                _view.DisplayPlanets(planets);
                _view.ShowMessage($"Найдено {planets.Count()} планет", MessageType.Info);
            }
            catch (Exception ex)
            {
                _view.ShowMessage($"Ошибка при поиске планет: {ex.Message}", MessageType.Error);
            }
        }

        public void LoadStatistics()
        {
            try
            {
                var statistics = _planetLogic.GetPlanetStatistics();
                _view.DisplayStatistics(statistics);
            }
            catch (Exception ex)
            {
                _view.ShowMessage($"Ошибка при загрузке статистики: {ex.Message}", MessageType.Error);
            }
        }

        public void GroupPlanetsByType()
        {
            try
            {
                var groupedPlanets = _planetLogic.GroupPlanetsByType();
                _view.DisplayGroupedPlanets(groupedPlanets);
            }
            catch (Exception ex)
            {
                _view.ShowMessage($"Ошибка при группировке планет: {ex.Message}", MessageType.Error);
            }
        }

        public void FilterPlanetsWithAtmosphere(decimal minDistance, decimal maxDistance)
        {
            try
            {
                var planets = _planetLogic.GetPlanetsWithAtmosphereInRange(minDistance, maxDistance);
                _view.DisplayPlanets(planets);
                _view.ShowMessage($"Найдено {planets.Count()} планет с атмосферой в диапазоне", MessageType.Info);
            }
            catch (Exception ex)
            {
                _view.ShowMessage($"Ошибка при фильтрации планет: {ex.Message}", MessageType.Error);
            }
        }

        public void LoadRepositoryInfo()
        {
            try
            {
                var info = _planetLogic.GetRepositoryInfo();
                _view.DisplayRepositoryInfo(info);
            }
            catch (Exception ex)
            {
                _view.ShowMessage($"Ошибка при загрузке информации о репозитории: {ex.Message}", MessageType.Error);
            }
        }

        private void OnPlanetCreated(object sender, PlanetEventArgs e)
        {
            _view.ShowMessage($"Событие: создана новая планета '{e.Planet.Name}'", MessageType.Info);
        }

        private void OnPlanetUpdated(object sender, PlanetEventArgs e)
        {
            _view.ShowMessage($"Событие: планета '{e.Planet.Name}' обновлена", MessageType.Info);
        }

        private void OnPlanetDeleted(object sender, PlanetDeletedEventArgs e)
        {
            _view.ShowMessage($"Событие: планета с ID {e.PlanetId} удалена", MessageType.Info);
        }

        private void OnPlanetsLoaded(object sender, PlanetsLoadedEventArgs e)
        {
            _view.ShowMessage($"Событие: загружено {e.Planets.Count()} планет", MessageType.Info);
        }

        private void OnOperationFailed(object sender, PlanetOperationFailedEventArgs e)
        {
            _view.ShowMessage($"Ошибка операции '{e.OperationName}': {e.ErrorMessage}", MessageType.Error);
        }

        private void UnsubscribeFromEvents()
        {
            if (_planetLogic is PlanetLogic logic)
            {
                logic.PlanetCreated -= OnPlanetCreated;
                logic.PlanetUpdated -= OnPlanetUpdated;
                logic.PlanetDeleted -= OnPlanetDeleted;
                logic.PlanetsLoaded -= OnPlanetsLoaded;
                logic.OperationFailed -= OnOperationFailed;
            }
        }

        #region IDisposable Implementation

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposed)
            {
                if (disposing)
                {
                    UnsubscribeFromEvents();
                }
                _disposed = true;
            }
        }

        ~PlanetPresenter()
        {
            Dispose(false);
        }

        #endregion
    }
}