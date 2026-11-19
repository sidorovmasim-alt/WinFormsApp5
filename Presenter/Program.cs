using BusinessLogic;
using Microsoft.EntityFrameworkCore.Metadata.Internal;
using Ninject;
using Shared;
using System.Windows.Forms;
using WinFormsApp5;


namespace Presenter
{
    internal class Program
    {
        static void Main(string[] args)
        {
            ApplicationConfiguration.Initialize();
            IKernel ninjectKernel = new StandardKernel(new SimpleConfigModule());
            Interfacelogic logic = ninjectKernel.Get<Interfacelogic>();
            Console.WriteLine("Выберите интерфейс:");
            Console.WriteLine("1 - WinForms (Графический)");
            Console.WriteLine("2 - Консоль (Текстовый)");

            string choice = Console.ReadLine();

            IView view;

            if (choice == "1")
            {
                ApplicationConfiguration.Initialize();
                view = new Spacecrafts();
            }
            else
            {
                Console.Clear();
                view = new ConsoleApp1.Program();
            }
            var presenter = new SpacecraftPresenter(view, logic);
            view.Run();
        }
    }
}
