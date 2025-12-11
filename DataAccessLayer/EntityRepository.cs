using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
// DataAccessLayer/EntityRepository.cs
using System.Data.Entity;
using Models;

namespace DataAccessLayer
{
    /// <summary>
    /// Реализация репозитория для работы с базой данных с использованием Entity Framework
    /// </summary>
    /// <typeparam name="T">Тип сущности, должен реализовывать IDomainObject</typeparam>
    public class EntityRepository<T> : IRepository<T> where T : class, IDomainObject
    {
        private readonly DbContext _context;
        private readonly DbSet<T> _dbSet;

        /// <summary>
        /// Инициализирует новый экземпляр Entity Framework репозитория
        /// </summary>
        /// <param name="context">Контекст базы данных Entity Framework</param>
        public EntityRepository(DbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _dbSet = context.Set<T>();
        }

        /// <summary>
        /// Добавляет новую сущность в базу данных
        /// </summary>
        /// <param name="item">Добавляемая сущность</param>
        public void Add(T item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));

            _dbSet.Add(item);
            _context.SaveChanges(); // Сохраняем изменения в БД
        }

        /// <summary>
        /// Получает все сущности из базы данных
        /// </summary>
        /// <returns>Коллекция всех сущностей</returns>
        public IEnumerable<T> ReadAll()
        {
            return _dbSet.ToList(); // Преобразуем в список
        }

        /// <summary>
        /// Получает сущность по идентификатору
        /// </summary>
        /// <param name="id">Идентификатор сущности</param>
        /// <returns>Найденная сущность или null</returns>
        public T ReadById(int id)
        {
            return _dbSet.Find(id); // Find ищет по первичному ключу
        }

        /// <summary>
        /// Обновляет существующую сущность в базе данных
        /// </summary>
        /// <param name="item">Сущность с обновленными данными</param>
        public void Update(T item)
        {
            if (item == null)
                throw new ArgumentNullException(nameof(item));

            // Помечаем сущность как измененную
            _context.Entry(item).State = EntityState.Modified;
            _context.SaveChanges(); // Сохраняем изменения
        }

        /// <summary>
        /// Удаляет сущность по идентификатору
        /// </summary>
        /// <param name="id">Идентификатор сущности для удаления</param>
        public void Delete(int id)
        {
            var item = _dbSet.Find(id); // Находим сущность
            if (item != null)
            {
                _dbSet.Remove(item); // Удаляем
                _context.SaveChanges(); // Сохраняем изменения
            }
        }
    }
}