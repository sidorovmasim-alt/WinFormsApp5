using System;
using System.Windows.Controls;
using Shared;

namespace WpfApp2
{
    /// <summary>
    /// Базовый класс для всех представлений (View) в приложении.
    /// Наследуется от UserControl, чтобы его можно было встраивать в окна WPF.
    /// Содержит общую логику для привязки ViewModel и уведомления о закрытии View.
    /// </summary>
    public class BaseView : UserControl
    {
        /// <summary>
        /// Ссылка на ViewModel, привязанную к данному представлению.
        /// </summary>
        public IViewModel? BoundViewModel { get; private set; }

        /// <summary>
        /// Событие, возникающее, когда View инициирует своё закрытие.
        /// На него подписывается ViewManager, чтобы закрыть соответствующее окно.
        /// </summary>
        public event Action<BaseView>? ViewClosed;
        /// <summary>
        /// Привязывает переданную ViewModel к View через свойство DataContext.
        /// </summary>
        /// <param name="viewModel">Экземпляр ViewModel.</param>
        public void BindViewModel(IViewModel viewModel)
        {
            BoundViewModel = viewModel;
            DataContext = viewModel;
        }

        /// <summary>
        /// Инициирует закрытие View. 
        /// Вызывается из кода.
        /// </summary>
        public void CloseView()
        {
            ViewClosed?.Invoke(this);
        }
    }
}