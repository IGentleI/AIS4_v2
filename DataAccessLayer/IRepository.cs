using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
// DataAccessLayer/IRepository.cs
using Models;

namespace DataAccessLayer
{
    /// <summary>
    /// Обобщенный интерфейс репозитория для работы с сущностями доменной модели
    /// </summary>
    /// <typeparam name="T">Тип сущности, должен реализовывать интерфейс IDomainObject</typeparam>
    public interface IRepository<T> where T : IDomainObject
    {
        /// <summary>
        /// Добавляет новую сущность в хранилище
        /// </summary>
        /// <param name="item">Добавляемая сущность</param>
        void Add(T item);

        /// <summary>
        /// Получает все сущности из хранилища
        /// </summary>
        /// <returns>Коллекция всех сущностей</returns>
        IEnumerable<T> ReadAll();

        /// <summary>
        /// Получает сущность по идентификатору
        /// </summary>
        /// <param name="id">Идентификатор сущности</param>
        /// <returns>Найденная сущность или null</returns>
        T ReadById(int id);

        /// <summary>
        /// Обновляет существующую сущность в хранилище
        /// </summary>
        /// <param name="item">Сущность с обновленными данными</param>
        void Update(T item);

        /// <summary>
        /// Удаляет сущность по идентификатору
        /// </summary>
        /// <param name="id">Идентификатор сущности для удаления</param>
        void Delete(int id);
    }
}