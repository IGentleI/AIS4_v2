﻿using Planeta.Model;
using System.Collections.Generic;

namespace Planeta.Logic
{
    /// <summary>
    /// Определяет контракт для сервиса управления планетами солнечной системы
    /// Реализует принцип разделения интерфейсов (Interface Segregation) - предоставляет минимальный необходимый набор методов для клиентов
    /// Соответствует принципу инверсии зависимостей (Dependency Inversion) - клиенты зависят от абстракции, а не от конкретной реализации
    /// Предоставляет упрощенный API для внешних потребителей
    /// </summary>
    public interface IPlanetService
    {
        /// <summary>
        /// Создает новую планету в солнечной системе с указанными характеристиками
        /// </summary>
        /// <param name="name">Уникальное название планеты. Не может быть пустым или null</param>
        /// <param name="mass">Масса планеты в кг × 10^24. Должна быть положительным числом</param>
        /// <param name="distance">Расстояние от Солнца в млн км. Должно быть положительным числом</param>
        /// <param name="hasAtmosphere">Признак наличия атмосферы у планеты</param>
        /// <param name="planetType">Астрономический тип планеты (Terrestrial, Gas Giant, Ice Giant, Dwarf Planet)</param>
        /// <returns>Созданный объект Planet с присвоенным идентификатором</returns>
        /// <exception cref="System.ArgumentException">Выбрасывается при невалидных входных параметрах</exception>
        Planet CreatePlanet(string name, decimal mass, decimal distance, bool hasAtmosphere, string planetType);

        /// <summary>
        /// Удаляет планету из системы по указанному идентификатору
        /// </summary>
        /// <param name="id">Уникальный идентификатор удаляемой планеты</param>
        /// <returns>True если планета успешно удалена, False если планета с указанным идентификатором не найдена</returns>
        bool DeletePlanet(int id);

        /// <summary>
        /// Получает детальную информацию о планете по ее идентификатору
        /// </summary>
        /// <param name="id">Уникальный идентификатор искомой планеты</param>
        /// <returns>Объект Planet с полной информацией о планете или null если планета не найдена</returns>
        Planet GetPlanet(int id);

        /// <summary>
        /// Возвращает полную коллекцию всех планет солнечной системы
        /// </summary>
        /// <returns>Перечисление всех объектов Planet в системе. Возвращает пустую коллекцию если планет нет</returns>
        IEnumerable<Planet> GetAllPlanets();

        /// <summary>
        /// Выполняет полное обновление всех характеристик планеты
        /// </summary>
        /// <param name="id">Идентификатор обновляемой планеты</param>
        /// <param name="name">Новое название планеты. Не может быть пустым или null</param>
        /// <param name="mass">Новая масса планеты в кг × 10^24</param>
        /// <param name="distance">Новое расстояние от Солнца в млн км</param>
        /// <param name="hasAtmosphere">Новое значение наличия атмосферы</param>
        /// <param name="planetType">Новый астрономический тип планеты</param>
        /// <returns>True если обновление выполнено успешно, False если планета с указанным идентификатором не найдена</returns>
        /// <exception cref="System.ArgumentException">Выбрасывается при невалидных входных параметрах</exception>
        bool UpdatePlanet(int id, string name, decimal mass, decimal distance, bool hasAtmosphere, string planetType);

        /// <summary>
        /// Выполняет поиск планет по подстроке в названии с регистронезависимым сравнением
        /// </summary>
        /// <param name="searchTerm">Текст для поиска в названиях планет. Поиск выполняется по частичному совпадению</param>
        /// <returns>Коллекция планет, названия которых содержат указанную подстроку. Возвращает пустую коллекцию если совпадений не найдено</returns>
        /// <exception cref="System.ArgumentNullException">Выбрасывается если searchTerm является null</exception>
        IEnumerable<Planet> SearchPlanetsByName(string searchTerm);

        /// <summary>
        /// Получает диагностическую информацию о используемом репозитории данных
        /// </summary>
        /// <returns>Объект RepositoryInfo с метаданными репозитория</returns>
        RepositoryInfo GetRepositoryInfo();
    }
}
