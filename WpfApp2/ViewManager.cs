using Ninject;
using Shared;
using System;
using System;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using ViewModel;


namespace WpfApp2
{
    /// <summary>
    /// Менеджер представлений (ViewManager).
    /// Отвечает за создание окон, связывание их с ViewModel и управление их жизненным циклом.
    /// Является частью паттерна ViewModel-First, скрывая от ViewModel детали работы с WPF-окнами.
    /// </summary>
    public class ViewManager : IViewManager
    {
        private VMManager _vmManager;
        private IKernel _kernel;
        private Dictionary<IViewModel, Window> openWindows = new Dictionary<IViewModel, Window>();
        private Window? mainWindow;
        /// <summary>
        /// конструктор ViewManager
        /// </summary>
        /// <param name="kernel"></param>
        public ViewManager(IKernel kernel)
        {
            _kernel = kernel;
            _vmManager = new VMManager(_kernel, this);
            _vmManager.OnViewModelReady += ShowView;
        }
        /// <summary>
        /// запускает viewmodelmanager
        /// </summary>
        public void Run()
        {
            _vmManager.Start();
        }

        /// <summary>
        /// Создает и отображает главное окно приложения с переданной ViewModel.
        /// </summary>
        /// <param name="viewModel">Главная ViewModel.</param>
        //public void ShowMainView(IViewModel viewModel)
        //{
        //    MainView view = new MainView();
        //    view.BindViewModel(viewModel);

        //    MainWindow window = new MainWindow();
        //    window.Content = view; 

        //    mainWindow = window;
        //    openWindows[viewModel] = window;

        //    view.ViewClosed += (v) => window.Close();
        //    window.Closed += (s, e) => openWindows.Remove(viewModel);
        //    window.Show();
        //}

        ///// <summary>
        ///// Создает и открывает модальное окно ввода текстового значения.
        ///// </summary>
        ///// <param name="viewModel">ViewModel окна ввода (InputVM).</param>
        ///// <returns>true, если пользователь нажал "ОК"; иначе false.</returns>
        //public bool ShowInputView(IViewModel viewModel)
        //{
        //    var inputVM = viewModel as InputVM;
        //    if (inputVM == null) return false;


        //    InputView view = new InputView();
        //    view.BindViewModel(inputVM);


        //    Window window = new Window
        //    {
        //        Content = view,
        //        Title = "Ввод данных",
        //        SizeToContent = SizeToContent.WidthAndHeight,
        //        WindowStartupLocation = WindowStartupLocation.CenterOwner
        //    };

        //    if (mainWindow != null && mainWindow.IsVisible)
        //    {
        //        window.Owner = mainWindow;
        //    }


        //    inputVM.OnCloseRequested = (result) =>
        //    {
        //        window.DialogResult = result;
        //    };

        //    bool? dialogResult = window.ShowDialog();
        //    return dialogResult == true;
        //}

        /// <summary>
        /// Создает и открывает модальное окно ввода текстового значения.
        /// </summary>
        /// <param name="viewModel">ViewModel окна ввода (InputVM).</param>
        /// <returns>true, если пользователь нажал "ОК"; иначе false.</returns>
        public void ShowView(IViewModel viewModel)
        {
            if (viewModel is EntityVM)
            {
                MainView view = new MainView();
                view.BindViewModel(viewModel);

                MainWindow window = new MainWindow();
                window.Content = view;

                mainWindow = window;
                openWindows[viewModel] = window;

                view.ViewClosed += (v) => window.Close();
                window.Closed += (s, e) => openWindows.Remove(viewModel);

                window.Show();
            }
            else if (viewModel is InputVM)
            {
                InputView view = new InputView();
                view.BindViewModel(viewModel);

                Window window = new Window
                {
                    Content = view,
                    Title = "Ввод данных",
                    SizeToContent = SizeToContent.WidthAndHeight,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner
                };

                if (mainWindow != null && mainWindow.IsVisible)
                {
                    window.Owner = mainWindow;
                }

                openWindows[viewModel] = window;
                window.ShowDialog(); 
            }
        }

        /// <summary>
        /// Закрывает окно, связанное с указанной ViewModel.
        /// </summary>
        public void CloseView(IViewModel viewModel, bool? dialogResult = null)
        {
            if (openWindows.ContainsKey(viewModel))
            {
                var window = openWindows[viewModel];
                if (dialogResult.HasValue)
                {
                    window.DialogResult = dialogResult;
                }
                window.Close();
            }
        }
        /// <summary>
        /// Показывает информационное сообщение.
        /// </summary>
        public void ShowMessage(string message)
        {
            MessageBox.Show(message, "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }
        /// <summary>
        /// Показывает сообщение об ошибке.
        /// </summary>
        public void ShowError(string message)
        {
            MessageBox.Show(message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
