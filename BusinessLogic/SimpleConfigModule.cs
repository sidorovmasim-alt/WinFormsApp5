using ClassLibrary1;
using DataAccessLayer;
using DataAccessLayer.Repositories;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Ninject;
using Ninject.Modules;
using System.Data;

namespace BusinessLogic
{
    public class SimpleConfigModule : NinjectModule
    {
        /// <summary>
        /// Настраивает IoC-контейнер Ninject. 
        /// Регистрирует зависимости для работы приложения:
        /// <list type="bullet">
        /// <item>Привязывает интерфейсы стратегий (<see cref="Interfacesorter"/>, <see cref="Interfacefilter"/>) 
        /// к их конкретным реализациям с использованием именованных привязок.</item>
        /// <item>Настраивает параметры подключения (строку подключения) для Entity Framework Core.</item>
        /// <item>Регистрирует <see cref="AppDbContext"/> и репозиторий <see cref="EntityRepository{T}"/> в качестве реализации по умолчанию (Singleton).</item>
        /// </summary>
        public override void Load()
        {
            string selected = "d";

            
                Bind<Interfacesorter>().To<Spacecraftsorterbydate>().Named("ByDate");
            Bind<Interfacesorter>().To<Spacecraftsorterbytype>().Named("ByType");
            Bind<Interfacefilter>().To<Spacecraftfilterbycountry>().Named("ByContry");
            string cs = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\tanya\source\repos\WinFormsApp5\DataAccessLayer\DataAccessLayer.mdf;Integrated Security=True";
            if (selected =="EF")
            {
            
                Bind<DbContextOptions<AppDbContext>>().ToConstant(
                    new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(cs)

                        .Options
                );


                Bind<AppDbContext>().ToSelf().InSingletonScope();


                Bind<IRepository<Spacecraft>>().To<EntityRepository<Spacecraft>>()
                    .InSingletonScope();
            }

            else
            {

                Bind<IDbConnection>().To<SqlConnection>().InSingletonScope()
                    .WithConstructorArgument("connectionString", cs);


                Bind<IRepository<Spacecraft>>().To<DapperRepository<Spacecraft>>().InSingletonScope()
                    //.Named("Dapper")
                    .WithConstructorArgument("tableName", "Spacecrafts").WithConstructorArgument("connectionString", cs);
            }
            Bind<Interfacelogic>().To<Logic>()
                .WithConstructorArgument("sorterByDate", context => context.Kernel.Get<Interfacesorter>("ByDate"))
                .WithConstructorArgument("sorterByType", context => context.Kernel.Get<Interfacesorter>("ByType"))
                .WithConstructorArgument("filterByCountry", context => context.Kernel.Get<Interfacefilter>("ByContry"));
        }
    }
}
