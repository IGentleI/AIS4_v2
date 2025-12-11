using Models;

namespace Planeta.Model
{
    /// <summary>
    /// Представляет модель планеты в системе
    /// </summary>
    public class Planet : IDomainObject
    {
        /// <summary>
        /// Уникальный идентификатор планеты
        /// </summary>
        public int Id { get; set; }

        /// <summary>
        /// Название планеты
        /// </summary>
        public string Name { get; set; }

        /// <summary>
        /// Масса планеты (в относительных единицах)
        /// </summary>
        public decimal Mass { get; set; }

        /// <summary>
        /// Расстояние от Солнца (в астрономических единицах)
        /// </summary>
        public decimal DistanceFromSun { get; set; }

        /// <summary>
        /// Флаг наличия атмосферы
        /// </summary>
        public bool HasAtmosphere { get; set; }

        /// <summary>
        /// Тип планеты (землеподобная, газовый гигант и т.д.)
        /// </summary>
        public string PlanetType { get; set; }

        /// <summary>
        /// Конструктор по умолчанию
        /// </summary>
        public Planet() { }

        /// <summary>
        /// Инициализирует новый экземпляр планеты с указанными параметрами
        /// </summary>
        /// <param name="id">Идентификатор планеты</param>
        /// <param name="name">Название планеты</param>
        /// <param name="mass">Масса планеты</param>
        /// <param name="distance">Расстояние от Солнца</param>
        /// <param name="hasAtmosphere">Наличие атмосферы</param>
        /// <param name="planetType">Тип планеты</param>
        public Planet(int id, string name, decimal mass, decimal distance, bool hasAtmosphere, string planetType)
        {
            Id = id;
            Name = name;
            Mass = mass;
            DistanceFromSun = distance;
            HasAtmosphere = hasAtmosphere;
            PlanetType = planetType;
        }

        /// <summary>
        /// Возвращает строковое представление планеты
        /// </summary>
        /// <returns>Строка с описанием планеты</returns>
        public override string ToString()
        {
            return $"Планета {Name} (ID: {Id}) - Тип: {PlanetType}, Масса: {Mass} кг, Расстояние: {DistanceFromSun} млн км, Атмосфера: {(HasAtmosphere ? "Да" : "Нет")}";
        }
    }
}