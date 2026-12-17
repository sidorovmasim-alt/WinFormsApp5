using System.Windows;
using ViewModel;
using Shared;


namespace WpfApp1
{
    public class ViewManager: IViewManager
    {
        private Dictionary<IViewModel, ViewBase> openViews = new Dictionary<IViewModel, ViewBase>();

        /// <summary>
        /// Ссылка на открытое главное окно (используется как Owner для модальных диалогов).
        /// </summary>
        private ViewBase? mainView;

        /// <summary>
        /// Создаёт и открывает главное окно, привязывая к нему переданную ViewModel.
        /// </summary>
        /// <param name="viewModel">Главная ViewModel приложения.</param>
        public void ShowMainView(IViewModel viewModel)
        {
            MainWindow view = new MainWindow();
            view.BindViewModel(viewModel);

            mainView = view;
            openViews[viewModel] = view;
            view.ViewClosed += OnMainViewClosed;

            view.ShowView();
        }

        /// <summary>
        /// Удаляет закрытое главное окно из словаря открытых представлений.
        /// </summary>
        /// <param name="view">Закрытое главное окно.</param>
        private void OnMainViewClosed(ViewBase view)
        {
            if (view.BoundViewModel != null)
            {
                openViews.Remove(view.BoundViewModel);
            }
            if (mainView == view)
            {
                mainView = null;
            }
        }
        public bool ShowInputView(IViewModel viewModel)
        {
            InputWindow view = new InputWindow();
            return ShowModalView(view, viewModel);
        }

        /// <summary>
        /// Закрывает окно, связанное с указанной ViewModel.
        /// </summary>
        /// <param name="viewModel">ViewModel закрываемого окна.</param>
        /// <param name="dialogResult">Результат диалога для модального окна или null для обычного.</param>
        public void CloseView(IViewModel viewModel, bool? dialogResult = null)
        {
            if (openViews.ContainsKey(viewModel))
            {
                openViews[viewModel].CloseView(dialogResult);
            }
        }

        /// <summary>
        /// Показывает информационное сообщение в MessageBox.
        /// </summary>
        /// <param name="message">Текст сообщения.</param>
        public void ShowMessage(string message)
        {
            MessageBox.Show(message, "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        /// <summary>
        /// Показывает сообщение об ошибке в MessageBox.
        /// </summary>
        /// <param name="message">Текст сообщения об ошибке.</param>
        public void ShowError(string message)
        {
            MessageBox.Show(message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }

        /// <summary>
        /// Открывает модальное окно, связывает его с ViewModel и удаляет из словаря после закрытия.
        /// </summary>
        /// <param name="view">Экземпляр окна-наследника BaseView.</param>
        /// <param name="viewModel">ViewModel для данного окна.</param>
        /// <returns>true, если пользователь подтвердил действие; иначе false.</returns>
        private bool ShowModalView(ViewBase view, IViewModel viewModel)
        {
            view.BindViewModel(viewModel);

            if (mainView != null && mainView.IsVisible)
            {
                view.Owner = mainView;
            }

            openViews[viewModel] = view;
            bool result = view.ShowDialogView();
            openViews.Remove(viewModel);
            return result;
        }
        //private VMManager _vmManager;

        //// Словарь: ViewModel -> Функция, которая создает View
        //// Никаких Type и рефлексии, только строгие делегаты Func
        //private readonly Dictionary<Type, Func<ViewModelBase, ViewBase>> _viewFactory;

        //public ViewManager()
        //{
        //    // Регистрируем фабрики окон
        //    _viewFactory = new Dictionary<Type, Func<ViewModelBase, ViewBase>>
        //    {
        //        // Когда придет EntityVM, мы вызовем этот код:
        //        {
        //            typeof(EntityVM),
        //            (vm) =>
        //            {
        //                var window = new MainWindow();
        //                window.DataContext = vm; // Устанавливаем DataContext
        //                return window;
        //            }
        //        },
        //        // Сюда можно добавить другие View
        //        // { typeof(AddVM), (vm) => new AddView { DataContext = vm } }
        //    };

        //    _vmManager = new VMManager();
        //    _vmManager.OnViewModelReady += ShowView;
        //}

        //public void Run()
        //{
        //    _vmManager.Start();
        //}

        //// Метод без object и без рефлексии
        //private void ShowView(ViewModelBase viewModel)
        //{
        //    // Ищем фабрику для конкретной ViewModel
        //    if (_viewFactory.TryGetValue(viewModel.GetType(), out var factory))
        //    {
        //        // Вызываем фабрику (создаем окно)
        //        ViewBase view = factory(viewModel);

        //        // Показываем окно
        //        if (view is Window window)
        //        {
        //            window.Show();
        //        }
        //        else
        //        {
        //            // Если это UserControl, оборачиваем в окно
        //            Window wrapper = new Window { Content = view };
        //            wrapper.Show();
        //        }
        //    }
        //    else
        //    {
        //        throw new Exception($"View для {viewModel.GetType().Name} не зарегистрирована.");
        //    }
        //}
    }
}
