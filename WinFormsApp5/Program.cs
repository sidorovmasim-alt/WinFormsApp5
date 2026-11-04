using BusinessLogic;
using ClassLibrary1;
using DataAccessLayer;
using DataAccessLayer.Repositories;
using Microsoft.EntityFrameworkCore;
using Ninject;

namespace WinFormsApp5
{
    internal static class Program
    {
        private const string ConnectionString =
            "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\tanya\\source\\repos\\WinFormsApp5\\DataAccessLayer\\DataAccessLayer.mdf;Integrated Security=True";
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]

        static void Main()
        {

            ApplicationConfiguration.Initialize();

            // Инициализируем контейнер
            //IKernel ninjectKernel = new StandardKernel(new SimpleConfigModule());

            //// Получаем Logic через контейнер
            //Logic logic = ninjectKernel.Get<Logic>();

            // Передаем его в форму (если вы модифицировали конструктор формы)
            Application.Run(new Spacecrafts(/*logic*/));
        }
    }
}