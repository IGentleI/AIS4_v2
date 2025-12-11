using DataAccessLayer;
using Planeta.Model;
using System;
using System.Collections.Generic;
using System.Linq;

namespace Planeta.Logic
{
    public class PlanetLogic : IPlanetLogic
    {
        private readonly IRepository<Planet> _repository;

        // Реализация событий
        public event EventHandler<PlanetEventArgs> PlanetCreated;
        public event EventHandler<PlanetEventArgs> PlanetUpdated;
        public event EventHandler<PlanetDeletedEventArgs> PlanetDeleted;
        public event EventHandler<PlanetsLoadedEventArgs> PlanetsLoaded;
        public event EventHandler<PlanetOperationFailedEventArgs> OperationFailed;

        public PlanetLogic(IRepository<Planet> repository)
        {
            _repository = repository;
        }

        protected virtual void OnPlanetCreated(Planet planet)
        {
            PlanetCreated?.Invoke(this, new PlanetEventArgs(planet));
        }

        protected virtual void OnPlanetUpdated(Planet planet)
        {
            PlanetUpdated?.Invoke(this, new PlanetEventArgs(planet));
        }

        protected virtual void OnPlanetDeleted(int planetId)
        {
            PlanetDeleted?.Invoke(this, new PlanetDeletedEventArgs(planetId));
        }

        protected virtual void OnPlanetsLoaded(IEnumerable<Planet> planets)
        {
            PlanetsLoaded?.Invoke(this, new PlanetsLoadedEventArgs(planets));
        }

        protected virtual void OnOperationFailed(string operationName, string errorMessage)
        {
            OperationFailed?.Invoke(this,
                new PlanetOperationFailedEventArgs(operationName, errorMessage));
        }

        public Planet CreatePlanet(string name, decimal mass, decimal distance,
                                 bool hasAtmosphere, string planetType)
        {
            try
            {
                ValidatePlanetParameters(name, mass, distance);

                var planet = new Planet(0, name, mass, distance, hasAtmosphere, planetType);
                _repository.Add(planet);

                OnPlanetCreated(planet);
                return planet;
            }
            catch (Exception ex)
            {
                OnOperationFailed("CreatePlanet", ex.Message);
                throw;
            }
        }

        public bool DeletePlanet(int id)
        {
            try
            {
                var planet = GetPlanet(id);
                if (planet != null)
                {
                    _repository.Delete(id);
                    OnPlanetDeleted(id);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                OnOperationFailed("DeletePlanet", ex.Message);
                throw;
            }
        }

        public Planet GetPlanet(int id)
        {
            return _repository.ReadById(id);
        }

        public IEnumerable<Planet> GetAllPlanets()
        {
            var planets = _repository.ReadAll().ToList();
            OnPlanetsLoaded(planets);
            return planets;
        }

        public bool UpdatePlanet(int id, string name, decimal mass, decimal distance,
                               bool hasAtmosphere, string planetType)
        {
            try
            {
                ValidatePlanetParameters(name, mass, distance);

                var planet = GetPlanet(id);
                if (planet != null)
                {
                    planet.Name = name;
                    planet.Mass = mass;
                    planet.DistanceFromSun = distance;
                    planet.HasAtmosphere = hasAtmosphere;
                    planet.PlanetType = planetType;

                    _repository.Update(planet);
                    OnPlanetUpdated(planet);
                    return true;
                }
                return false;
            }
            catch (Exception ex)
            {
                OnOperationFailed("UpdatePlanet", ex.Message);
                throw;
            }
        }

        public bool UpdatePlanetPartial(int id, string name, decimal? mass, decimal? distance,
                                      bool? hasAtmosphere, string planetType)
        {
            try
            {
                var planet = GetPlanet(id);
                if (planet == null)
                    return false;

                if (!string.IsNullOrEmpty(name))
                    planet.Name = name;

                if (mass.HasValue && mass.Value > 0)
                    planet.Mass = mass.Value;

                if (distance.HasValue && distance.Value > 0)
                    planet.DistanceFromSun = distance.Value;

                if (hasAtmosphere.HasValue)
                    planet.HasAtmosphere = hasAtmosphere.Value;

                if (!string.IsNullOrEmpty(planetType))
                    planet.PlanetType = planetType;

                _repository.Update(planet);
                OnPlanetUpdated(planet);
                return true;
            }
            catch (Exception ex)
            {
                OnOperationFailed("UpdatePlanetPartial", ex.Message);
                throw;
            }
        }

        public Dictionary<string, List<Planet>> GroupPlanetsByType()
        {
            var planets = _repository.ReadAll();
            return planets.GroupBy(p => p.PlanetType)
                         .ToDictionary(g => g.Key, g => g.ToList());
        }

        public IEnumerable<Planet> GetPlanetsWithAtmosphereInRange(decimal minDistance, decimal maxDistance)
        {
            var planets = _repository.ReadAll();
            return planets.Where(p => p.HasAtmosphere &&
                                     p.DistanceFromSun >= minDistance &&
                                     p.DistanceFromSun <= maxDistance);
        }

        public IEnumerable<Planet> SearchPlanetsByName(string searchTerm)
        {
            var planets = _repository.ReadAll();
            return planets.Where(p => p.Name.ToLower().Contains(searchTerm.ToLower()));
        }

        public PlanetStatistics GetPlanetStatistics()
        {
            var planets = _repository.ReadAll().ToList();
            var averageMass = planets.Any() ? planets.Average(p => p.Mass) : 0;
            var averageDistance = planets.Any() ? planets.Average(p => p.DistanceFromSun) : 0;

            var planetTypes = planets.GroupBy(p => p.PlanetType)
                                    .ToDictionary(g => g.Key, g => g.Count());

            return new PlanetStatistics
            {
                TotalPlanets = planets.Count,
                PlanetsWithAtmosphere = planets.Count(p => p.HasAtmosphere),
                AverageMass = averageMass,
                AverageDistance = averageDistance,
                PlanetTypes = planetTypes
            };
        }

        public RepositoryInfo GetRepositoryInfo()
        {
            var repositoryType = _repository.GetType();
            var isAvailable = false;

            if (_repository is DapperRepository<Planet> dapperRepo)
            {
                isAvailable = dapperRepo.TestConnection();
            }
            else
            {
                isAvailable = true;
            }

            var repositoryTypeEnum = _repository is DapperRepository<Planet> ?
                RepositoryType.Dapper : RepositoryType.EntityFramework;

            return new RepositoryInfo
            {
                TypeName = repositoryType.Name,
                FullName = repositoryType.FullName,
                IsAvailable = isAvailable,
                RepositoryType = repositoryTypeEnum
            };
        }

        private void ValidatePlanetParameters(string name, decimal mass, decimal distance)
        {
            if (string.IsNullOrWhiteSpace(name))
                throw new ArgumentException("Название планеты не может быть пустым");

            if (mass <= 0)
                throw new ArgumentException("Масса планеты должна быть положительной");

            if (distance < 0)
                throw new ArgumentException("Расстояние не может быть отрицательным");
        }
    }
}