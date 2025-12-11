namespace Planeta.Logic
{
    /// <summary>
    /// Определяет технологии доступа к данным, поддерживаемые системой
    /// </summary>
    public enum RepositoryType
    {
        /// <summary>
        /// Репозиторий на основе Dapper ORM
        /// </summary>
        Dapper,

        /// <summary>
        /// Репозиторий на основе Entity Framework
        /// </summary>
        EntityFramework
    }
}
