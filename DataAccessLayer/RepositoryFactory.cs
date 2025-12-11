using System;
using System.Collections.Generic;
using System.Linq;
using Planeta.Model;

namespace DataAccessLayer
{
    /// <summary>
    /// Фабрика для создания репозиториев
    /// Реализует принцип Dependency Inversion
    /// </summary>
    public static class RepositoryFactory
    {
        private static string _defaultConnectionString = "YourDefaultConnectionString";

        /// <summary>
        /// Устанавливает строку подключения по умолчанию
        /// </summary>
        /// <param name="connectionString">Строка подключения к базе данных</param>
        public static void SetDefaultConnectionString(string connectionString)
        {
            _defaultConnectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
        }

        /// <summary>
        /// Создает репозиторий указанного типа
        /// </summary>
        /// <param name="type">Тип репозитория</param>
        /// <param name="connectionString">Строка подключения (опционально)</param>
        /// <returns>Экземпляр репозитория</returns>
        public static IRepository<Planet> CreateRepository(RepositoryType type, string connectionString = null)
        {
            var actualConnectionString = connectionString ?? _defaultConnectionString;

            switch (type)
            {
                case RepositoryType.Dapper:
                    return new DapperRepository<Planet>(actualConnectionString, "Planet");
                case RepositoryType.EntityFramework:
                    return new EntityRepository<Planet>(new PlanetContext());
                default:
                    throw new ArgumentException($"Unknown repository type: {type}");
            }
        }

        /// <summary>
        /// Создает репозиторий на основе конфигурации
        /// </summary>
        /// <param name="config">Конфигурация репозитория</param>
        /// <returns>Экземпляр репозитория</returns>
        public static IRepository<Planet> CreateRepository(RepositoryConfig config)
        {
            if (config == null)
                throw new ArgumentNullException(nameof(config));

            switch (config.Type)
            {
                case RepositoryType.Dapper:
                    return new DapperRepository<Planet>(
                        config.ConnectionString ?? _defaultConnectionString,
                        config.TableName ?? "Planet",
                        config.SchemaName ?? "dbo");

                case RepositoryType.EntityFramework:
                    return new EntityRepository<Planet>(new PlanetContext());

                default:
                    throw new ArgumentException($"Unknown repository type: {config.Type}");
            }
        }

        /// <summary>
        /// Получает все доступные типы репозиториев
        /// </summary>
        /// <returns>Коллекция доступных типов</returns>
        public static IEnumerable<RepositoryType> GetAvailableRepositoryTypes()
        {
            return Enum.GetValues(typeof(RepositoryType)).Cast<RepositoryType>();
        }

        /// <summary>
        /// Проверяет доступность репозитория указанного типа
        /// </summary>
        /// <param name="type">Тип репозитория</param>
        /// <param name="connectionString">Строка подключения (для Dapper)</param>
        /// <returns>True если репозиторий доступен, иначе False</returns>
        public static bool IsRepositoryAvailable(RepositoryType type, string connectionString = null)
        {
            try
            {
                var repository = CreateRepository(type, connectionString);

                if (repository is DapperRepository<Planet>)
                {
                    var dapperRepo = (DapperRepository<Planet>)repository;
                    return dapperRepo.TestConnection();
                }

                return true; // Для Entity Framework считаем доступным по умолчанию
            }
            catch
            {
                return false;
            }
        }
    }

    /// <summary>
    /// Типы репозиториев
    /// </summary>
    public enum RepositoryType
    {
        /// <summary>
        /// Репозиторий на основе Dapper
        /// </summary>
        Dapper,

        /// <summary>
        /// Репозиторий на основе Entity Framework
        /// </summary>
        EntityFramework
    }

    /// <summary>
    /// Конфигурация репозитория
    /// </summary>
    public class RepositoryConfig
    {
        /// <summary>
        /// Тип репозитория
        /// </summary>
        public RepositoryType Type { get; set; }

        /// <summary>
        /// Строка подключения к базе данных
        /// </summary>
        public string ConnectionString { get; set; }

        /// <summary>
        /// Название таблицы
        /// </summary>
        public string TableName { get; set; }

        /// <summary>
        /// Название схемы
        /// </summary>
        public string SchemaName { get; set; }

        /// <summary>
        /// Конструктор по умолчанию
        /// </summary>
        public RepositoryConfig()
        {
            SchemaName = "dbo";
        }
    }
}