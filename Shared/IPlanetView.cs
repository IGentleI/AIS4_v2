using Planeta.Logic;
using Planeta.Model;
using System;
using System.Collections.Generic;

namespace Planeta.Shared
{
    /// <summary>
    /// Интерфейс представления для работы с планетами
    /// Определяет контракт для отображения данных пользователю
    /// </summary>
    public interface IPlanetView
    {
        /// <summary>
        /// Отображает список всех планет
        /// </summary>
        void DisplayPlanets(IEnumerable<Planet> planets);

        /// <summary>
        /// Отображает информацию о конкретной планете
        /// </summary>
        void DisplayPlanet(Planet planet);

        /// <summary>
        /// Отображает сообщение пользователю
        /// </summary>
        void ShowMessage(string message, MessageType messageType);

        /// <summary>
        /// Отображает статистику планет
        /// </summary>
        void DisplayStatistics(PlanetStatistics statistics);

        /// <summary>
        /// Отображает группированные планеты по типам
        /// </summary>
        void DisplayGroupedPlanets(Dictionary<string, List<Planet>> groupedPlanets);

        /// <summary>
        /// Отображает информацию о репозитории
        /// </summary>
        void DisplayRepositoryInfo(RepositoryInfo info);

        /// <summary>
        /// Очищает текущее отображение
        /// </summary>
        void ClearDisplay();
    }

    /// <summary>
    /// Тип сообщения для отображения пользователю
    /// </summary>
    public enum MessageType
    {
        Info,
        Success,
        Warning,
        Error
    }
}