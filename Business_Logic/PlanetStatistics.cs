using System.Collections.Generic;

namespace Planeta.Logic
{
    /// <summary>
    /// Содержит агрегированные статистические данные о планетах солнечной системы
    /// Реализует принцип единственной ответственности - только хранение статистических данных
    /// </summary>
    public class PlanetStatistics
    {
        /// <summary>
        /// Общее количество планет в системе
        /// </summary>
        public int TotalPlanets { get; set; }

        /// <summary>
        /// Количество планет с атмосферой
        /// </summary>
        public int PlanetsWithAtmosphere { get; set; }

        /// <summary>
        /// Средняя масса всех планет в кг × 10^24
        /// </summary>
        public decimal AverageMass { get; set; }

        /// <summary>
        /// Среднее расстояние планет от Солнца в млн км
        /// </summary>
        public decimal AverageDistance { get; set; }

        /// <summary>
        /// Распределение планет по типам (ключ - тип, значение - количество)
        /// </summary>
        public Dictionary<string, int> PlanetTypes { get; set; }

        /// <summary>
        /// Инициализирует новый экземпляр статистики с пустым словарем типов планет
        /// </summary>
        public PlanetStatistics()
        {
            PlanetTypes = new Dictionary<string, int>();
        }
    }
}
