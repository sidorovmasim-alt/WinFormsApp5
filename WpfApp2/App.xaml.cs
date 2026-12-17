using BusinessLogic;
using Ninject;
using Shared; // Для IViewModel
using System.Configuration;
using System.Data;
using System.Windows;
using System.Windows;
using ViewModel;

namespace WpfApp2
{
    /// <summary>
    /// Класс приложения WPF.
    /// Выступает в роли Composition Root , где настраиваются зависимости (Ninject)
    /// и запускается основная логика через ViewManager.
    /// </summary>
    public partial class App : Application
    {
        /// <summary>
        /// Переопределенный метод запуска приложения.
        /// Инициализирует IoC-контейнер и запускает ViewManager (ViewModel-First).
        /// </summary>
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            IKernel kernel = new StandardKernel(new SimpleConfigModule());

            // Передаем kernel в ViewManager
            ViewManager viewManager = new ViewManager(kernel);

            // Запускаем
            viewManager.Run();
        }
    }
}
