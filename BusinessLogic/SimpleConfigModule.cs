using ClassLibrary1;
using DataAccessLayer;
using DataAccessLayer.Repositories;
using Microsoft.EntityFrameworkCore;
using Ninject.Modules;
using Microsoft.Data.SqlClient; // <--- ДОБАВИТЬ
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
                // 1. Биндим DbContextOptions (настройки для контекста)
                Bind<DbContextOptions<AppDbContext>>().ToConstant(
                    new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(cs)

                        .Options
                );

                // 2. Биндим сам контекст (Ninject теперь знает, что нужно передать в конструктор)
                Bind<AppDbContext>().ToSelf().InSingletonScope();

                // 3. Биндим EF-репозиторий (по умолчанию)
                Bind<IRepository<Spacecraft>>().To<EntityRepository<Spacecraft>>()
                    .InSingletonScope();
            }

            else
            {
                //4.Биндим IDbConnection для Dapper
                Bind<IDbConnection>().To<SqlConnection>().InSingletonScope()
                    .WithConstructorArgument("connectionString", cs);


                //5.Биндим Dapper - репозиторий под именем "Dapper"
                Bind<IRepository<Spacecraft>>().To<DapperRepository<Spacecraft>>().InSingletonScope()
                    //.Named("Dapper")
                    .WithConstructorArgument("tableName", "Spacecrafts").WithConstructorArgument("connectionString", cs);
            }
        }
    }
}
