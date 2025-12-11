using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Reflection;
using Dapper;
using Models;

namespace DataAccessLayer
{
    /// <summary>
    /// Реализация репозитория для работы с базой данных с использованием Dapper
    /// </summary>
    /// <typeparam name="T">Тип сущности, должен реализовывать IDomainObject</typeparam>
    public class DapperRepository<T> : IRepository<T> where T : class, IDomainObject
    {
        private readonly string _connectionString;
        private readonly string _tableName;
        private readonly string _schemaName;

        /// <summary>
        /// Инициализирует новый экземпляр Dapper репозитория
        /// </summary>
        /// <param name="connectionString">Строка подключения к базе данных</param>
        /// <param name="tableName">Название таблицы (по умолчанию имя типа T)</param>
        /// <param name="schemaName">Название схемы (по умолчанию "dbo")</param>
        public DapperRepository(string connectionString, string tableName = null, string schemaName = "dbo")
        {
            _connectionString = connectionString ?? throw new ArgumentNullException(nameof(connectionString));
            _schemaName = schemaName;
            _tableName = tableName ?? typeof(T).Name;


        }

        /// <summary>
        /// Добавляет новую сущность в базу данных
        /// </summary>
        /// <param name="item">Добавляемая сущность</param>
        public void Add(T item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));

            try
            {
                var sql = GenerateInsertSql();


                using (IDbConnection db = new SqlConnection(_connectionString))
                {
                    db.Open();
                    var id = db.ExecuteScalar<int>(sql, item);
                    item.Id = id;

                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Получает все сущности из базы данных
        /// </summary>
        /// <returns>Коллекция всех сущностей</returns>
        public IEnumerable<T> ReadAll()
        {
            try
            {
                var sql = $"SELECT * FROM {_schemaName}.{_tableName}";


                using (IDbConnection db = new SqlConnection(_connectionString))
                {
                    db.Open();
                    var result = db.Query<T>(sql).ToList();

                    return result;
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Получает сущность по идентификатору
        /// </summary>
        /// <param name="id">Идентификатор сущности</param>
        /// <returns>Найденная сущность или null</returns>
        public T ReadById(int id)
        {
            try
            {
                var sql = $"SELECT * FROM {_schemaName}.{_tableName} WHERE Id = @Id";


                using (IDbConnection db = new SqlConnection(_connectionString))
                {
                    db.Open();
                    var result = db.QueryFirstOrDefault<T>(sql, new { Id = id });

                    return result;
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Обновляет существующую сущность в базе данных
        /// </summary>
        /// <param name="item">Сущность с обновленными данными</param>
        public void Update(T item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));

            try
            {
                var sql = GenerateUpdateSql();


                using (IDbConnection db = new SqlConnection(_connectionString))
                {
                    db.Open();
                    int affectedRows = db.Execute(sql, item);

                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Удаляет сущность по идентификатору
        /// </summary>
        /// <param name="id">Идентификатор сущности для удаления</param>
        public void Delete(int id)
        {
            try
            {
                var sql = $"DELETE FROM {_schemaName}.{_tableName} WHERE Id = @Id";


                using (IDbConnection db = new SqlConnection(_connectionString))
                {
                    db.Open();
                    int affectedRows = db.Execute(sql, new { Id = id });

                    
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        /// <summary>
        /// Генерирует SQL запрос для вставки новой записи
        /// </summary>
        /// <returns>SQL запрос INSERT</returns>
        private string GenerateInsertSql()
        {
            var properties = GetWritableProperties();

            if (!properties.Any())
                throw new InvalidOperationException("Нет свойств для вставки");

            var columnNames = string.Join(", ", properties.Select(p => p.Name));
            var parameterNames = string.Join(", ", properties.Select(p => "@" + p.Name));

            return $@"INSERT INTO {_schemaName}.{_tableName} ({columnNames}) 
                      OUTPUT INSERTED.Id 
                      VALUES ({parameterNames})";
        }

        /// <summary>
        /// Генерирует SQL запрос для обновления записи
        /// </summary>
        /// <returns>SQL запрос UPDATE</returns>
        private string GenerateUpdateSql()
        {
            var properties = GetWritableProperties();

            if (!properties.Any())
                throw new InvalidOperationException("Нет свойств для обновления");

            var setClause = string.Join(", ", properties.Select(p => $"{p.Name} = @{p.Name}"));

            return $@"UPDATE {_schemaName}.{_tableName} 
                      SET {setClause} 
                      WHERE Id = @Id";
        }

        /// <summary>
        /// Получает список свойств доступных для записи (исключая Id)
        /// </summary>
        /// <returns>Список свойств для записи</returns>
        private List<PropertyInfo> GetWritableProperties()
        {
            return typeof(T).GetProperties()
                .Where(p => p.Name != "Id" && p.CanWrite)
                .ToList();
        }

        /// <summary>
        /// Выполняет произвольный SQL запрос с параметрами
        /// </summary>
        /// <param name="sql">SQL запрос</param>
        /// <param name="parameters">Параметры запроса</param>
        /// <returns>Коллекция результатов</returns>
        public IEnumerable<T> Query(string sql, object parameters = null)
        {
            try
            {


                using (IDbConnection db = new SqlConnection(_connectionString))
                {
                    db.Open();
                    return db.Query<T>(sql, parameters);
                }
            }
            catch (Exception ex)
            {

                throw;
            }
        }

        /// <summary>
        /// Выполняет произвольный SQL запрос (не возвращающий результат)
        /// </summary>
        /// <param name="sql">SQL запрос</param>
        /// <param name="parameters">Параметры запроса</param>
        /// <returns>Количество обработанных строк</returns>
        public int Execute(string sql, object parameters = null)
        {
            try
            {


                using (IDbConnection db = new SqlConnection(_connectionString))
                {
                    db.Open();
                    return db.Execute(sql, parameters);
                }
            }
            catch (Exception ex)
            {
                throw;
            }
        }

        /// <summary>
        /// Проверяет подключение к базе данных
        /// </summary>
        /// <returns>True если подключение успешно, иначе False</returns>
        public bool TestConnection()
        {
            try
            {
                using (IDbConnection db = new SqlConnection(_connectionString))
                {
                    db.Open();
                    var result = db.ExecuteScalar<int>("SELECT 1");
                    return true;
                }
            }
            catch (Exception ex)
            {
                return false;
            }
        }

        /// <summary>
        /// Получает информацию о структуре таблицы из базы данных
        /// </summary>
        public void GetTableInfo()
        {
            try
            {
                var sql = @"
                    SELECT 
                        TABLE_NAME,
                        COLUMN_NAME,
                        DATA_TYPE,
                        IS_NULLABLE
                    FROM INFORMATION_SCHEMA.COLUMNS 
                    WHERE TABLE_NAME = @TableName
                    ORDER BY ORDINAL_POSITION";

                using (IDbConnection db = new SqlConnection(_connectionString))
                {
                    db.Open();
                    var columns = db.Query(sql, new { TableName = _tableName });

                }
            }
            catch (Exception ex)
            {
            }
        }
    }
}