using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;

namespace WPFView1
{
    public class ViewManager : IViewManager
    {
        // Словарь хранит связку: ViewModel -> Окно (Window), в котором она отображается
        private Dictionary<IViewModel, Window> openViews = new Dictionary<IViewModel, Window>();

        // Ссылка на главное окно (для Owner у модальных окон)
        private Window? mainWindow;

        public void ShowMainView(IViewModel viewModel)
        {
            // 1. Создаем View (UserControl)
            MainWindow view = new MainWindow();
            view.BindViewModel(viewModel);

            mainWindow = view;
            openViews[viewModel] = view;

            // Подписываемся на закрытие
            view.ViewClosed += OnMainViewClosed;
            view.Closed += (s, e) => OnMainViewClosed(view); // Если закрыли крестиком

            // Показываем
            view.Show();
        }

        public bool ShowInputView(IViewModel viewModel)
        {
            InputView view = new InputView(); // Ваш UserControl для ввода

            // Оборачиваем в окно
            Window window = new Window
            {
                Content = view,
                Title = "Ввод данных",
                Width = 400,
                Height = 300,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            if (mainWindow != null && mainWindow.IsVisible)
            {
                window.Owner = mainWindow; // Делаем главное окно владельцем
            }

            // Показываем как модальное окно (ShowDialog)
            return ShowModalView(view, window, viewModel);
        }

        /// <summary>
        /// Открывает модальное окно и возвращает результат.
        /// </summary>
        private bool ShowModalView(ViewBase view, Window window, IViewModel viewModel)
        {
            view.BindViewModel(viewModel);

            openViews[viewModel] = window;

            // Подписываемся на событие из View, чтобы закрыть окно с нужным результатом
            view.ViewClosed += (v) =>
            {
                window.DialogResult = true; // Или можно передавать результат через ViewModel
            };

            // Показываем окно модально
            bool? result = window.ShowDialog();

            openViews.Remove(viewModel);
            return result == true;
        }

        /// <summary>
        /// Закрывает окно по его ViewModel.
        /// </summary>
        public void CloseView(IViewModel viewModel, bool? dialogResult = null)
        {
            if (openViews.ContainsKey(viewModel))
            {
                var window = openViews[viewModel];
                if (dialogResult.HasValue && window.IsLoaded)
                {
                    window.DialogResult = dialogResult;
                }
                window.Close(); // Закрываем само окно
            }
        }

        /// <summary>
        /// Очищает словарь при закрытии окна.
        /// </summary>
        private void OnWindowClosed(IViewModel viewModel)
        {
            openViews.Remove(viewModel);
            if (openViews.Count == 0)
            {
                mainWindow = null;
            }
        }

        public void ShowMessage(string message)
        {
            MessageBox.Show(message, "Информация", MessageBoxButton.OK, MessageBoxImage.Information);
        }

        public void ShowError(string message)
        {
            MessageBox.Show(message, "Ошибка", MessageBoxButton.OK, MessageBoxImage.Error);
        }
    }
}
