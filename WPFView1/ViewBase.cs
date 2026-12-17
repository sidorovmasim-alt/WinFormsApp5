
using System.Windows;
using System.Windows.Controls;
using Shared;


namespace WPFView1
{
    public class ViewBase : UserControl
    {
        public IViewModel? BoundViewModel { get; private set; }

        /// <summary>
        /// Событие, возникающее при «закрытии» View (например, когда пользователь нажал "Выход").
        /// </summary>
        public event Action<ViewBase>? ViewClosed;

        /// <summary>
        /// Привязывает переданную ViewModel к View через свойство DataContext.
        /// </summary>
        /// <param name="viewModel">Экземпляр ViewModel для данного View.</param>
        public void BindViewModel(IViewModel viewModel)
        {
            BoundViewModel = viewModel;
            DataContext = viewModel;
        }

        /// <summary>
        /// Вызывает событие закрытия View. 
        /// Обычно вызывается из ViewModel или View, когда работа с этим экраном завершена.
        /// </summary>
        public void CloseView()
        {
            ViewClosed?.Invoke(this);
        }
    }

}
