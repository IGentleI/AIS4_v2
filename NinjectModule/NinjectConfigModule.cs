using Ninject.Modules;
using DataAccessLayer;
using Planeta.Logic;
using Planeta.Model;

namespace Planeta.DIModule
{
    public class NinjectConfigModule : NinjectModule
    {
        public override void Load()
        {
            // Жестко заданная строка подключения
            string connectionString = "Server=VANYA\\SQLEXPRESS;Database=PlanetsDB;Trusted_Connection=True;";

            // Регистрируем фабричный метод для создания репозитория
            Bind<IRepository<Planet>>()
                .ToMethod(ctx => new DapperRepository<Planet>(connectionString))
                .InSingletonScope();

            // Другие зависимости
            Bind<IPlanetLogic>().To<PlanetLogic>().InSingletonScope();
            Bind<IPlanetService>().To<PlanetService>().InSingletonScope();
        }
    }
}