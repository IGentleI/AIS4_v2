using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using Planeta.Model; // Исправлено: Model вместо Models

namespace DataAccessLayer
{
    /// <summary>
    /// Контекст базы данных Entity Framework для работы с планетами
    /// </summary>
    public class PlanetContext : DbContext
    {
        /// <summary>
        /// Инициализирует новый экземпляр контекста базы данных планет
        /// </summary>
        public PlanetContext() : base("name=PlanetsDB")
        {
            Database.SetInitializer<PlanetContext>(null);
        }

        /// <summary>
        /// Набор данных планет
        /// </summary>
        public DbSet<Planet> Planets { get; set; }

        /// <summary>
        /// Настраивает модель базы данных при создании
        /// </summary>
        /// <param name="modelBuilder">Построитель модели Entity Framework</param>
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Planet>().ToTable("Planet");
            base.OnModelCreating(modelBuilder);
        }
    }
}