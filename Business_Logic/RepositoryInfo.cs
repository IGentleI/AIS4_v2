namespace Planeta.Logic
{
    /// <summary>
    /// Содержит метаинформацию о используемом репозитории данных
    /// Реализует принцип единственной ответственности - только хранение информации о репозитории
    /// </summary>
    public class RepositoryInfo
    {
        /// <summary>
        /// Короткое имя типа репозитория
        /// </summary>
        public string TypeName { get; set; }

        /// <summary>
        /// Полное имя типа включая namespace
        /// </summary>
        public string FullName { get; set; }

        /// <summary>
        /// Признак доступности репозитория для операций
        /// </summary>
        public bool IsAvailable { get; set; }

        /// <summary>
        /// Тип технологии доступа к данным
        /// </summary>
        public RepositoryType RepositoryType { get; set; }
    }
}
