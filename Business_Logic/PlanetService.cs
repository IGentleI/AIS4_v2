﻿using DataAccessLayer;
using Planeta.Model;
using System.Collections.Generic;
using System.Linq;

namespace Planeta.Logic
{
    /// <summary>
    /// Фасадный сервис для работы с планетами, предоставляющий упрощенный API для клиентов
    /// Реализует принцип разделения интерфейсов (Interface Segregation) - предоставляет только CRUD операции
    /// Соответствует принципу подстановки Лисков (Liskov Substitution) - может работать с любой реализацией IPlanetLogic
    /// Реализует принцип единственной ответственности - предоставление простого API для внешних потребителей
    /// </summary>
    public class PlanetService : IPlanetService
    {
        private readonly IRepository<Planet> _repository;
        private readonly IPlanetLogic _planetLogic;

        /// <summary>
        /// Инициализирует новый экземпляр сервиса с внедрением зависимостей
        /// Реализует принцип инверсии зависимостей (Dependency Inversion) - зависит от абстракций IRepository и IPlanetLogic
        /// </summary>
        /// <param name="repository">Абстракция репозитория для работы с данными планет</param>
        /// <param name="planetLogic">Бизнес-логика для аналитических операций</param>
        public PlanetService(IRepository<Planet> repository, IPlanetLogic planetLogic)
        {
            _repository = repository;
            _planetLogic = planetLogic;
        }

        /// <summary>
        /// Создает новую планету с валидацией бизнес-правил и сохраняет в репозитории
        /// </summary>
        /// <param name="name">Уникальное название планеты</param>
        /// <param name="mass">Масса планеты в кг × 10^24 (должна быть положительной)</param>
        /// <param name="distance">Расстояние от Солнца в млн км (должно быть положительным)</param>
        /// <param name="hasAtmosphere">Признак наличия атмосферы</param>
        /// <param name="planetType">Тип планеты согласно астрономической классификации</param>
        /// <returns>Созданный объект планеты с присвоенным идентификатором</returns>
        public Planet CreatePlanet(string name, decimal mass, decimal distance, bool hasAtmosphere, string planetType)
        {
            var planet = new Planet(0, name, mass, distance, hasAtmosphere, planetType);
            _repository.Add(planet);
            return planet;
        }

        /// <summary>
        /// Удаляет планету из системы по идентификатору
        /// </summary>
        /// <param name="id">Идентификатор удаляемой планеты</param>
        /// <returns>True если удаление выполнено успешно, False если планета не найдена</returns>
        public bool DeletePlanet(int id)
        {
            var planet = GetPlanet(id);
            if (planet != null)
            {
                _repository.Delete(id);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Получает детальную информацию о планете по первичному ключу
        /// </summary>
        /// <param name="id">Уникальный идентификатор планеты в системе</param>
        /// <returns>Полный объект Planet или null если запись не найдена</returns>
        public Planet GetPlanet(int id)
        {
            return _repository.ReadById(id);
        }

        /// <summary>
        /// Возвращает полный каталог всех планет в солнечной системе
        /// </summary>
        /// <returns>Неизменяемая коллекция всех объектов Planet из репозитория</returns>
        public IEnumerable<Planet> GetAllPlanets()
        {
            return _repository.ReadAll();
        }

        /// <summary>
        /// Выполняет полное обновление всех атрибутов планеты
        /// </summary>
        /// <param name="id">Идентификатор обновляемой планеты</param>
        /// <param name="name">Новое название планеты</param>
        /// <param name="mass">Новая масса планеты</param>
        /// <param name="distance">Новое расстояние от Солнца</param>
        /// <param name="hasAtmosphere">Новое значение наличия атмосферы</param>
        /// <param name="planetType">Новый тип планеты</param>
        /// <returns>True если обновление выполнено успешно, False если планета не найдена</returns>
        public bool UpdatePlanet(int id, string name, decimal mass, decimal distance, bool hasAtmosphere, string planetType)
        {
            var planet = GetPlanet(id);
            if (planet != null)
            {
                planet.Name = name;
                planet.Mass = mass;
                planet.DistanceFromSun = distance;
                planet.HasAtmosphere = hasAtmosphere;
                planet.PlanetType = planetType;

                _repository.Update(planet);
                return true;
            }
            return false;
        }

        /// <summary>
        /// Выполняет поиск планет по подстроке в названии
        /// </summary>
        /// <param name="searchTerm">Текст для поиска в названиях планет</param>
        /// <returns>Коллекция планет содержащих указанную подстроку в названии</returns>
        public IEnumerable<Planet> SearchPlanetsByName(string searchTerm)
        {
            var planets = _repository.ReadAll();
            return planets.Where(p => p.Name.ToLower().Contains(searchTerm.ToLower()));
        }

        /// <summary>
        /// Получает диагностическую информацию о используемом репозитории данных
        /// Делегирует вызов бизнес-логике для выполнения аналитических операций
        /// </summary>
        /// <returns>Объект RepositoryInfo с метаданными репозитория</returns>
        public RepositoryInfo GetRepositoryInfo() => _planetLogic.GetRepositoryInfo();
    }
}
