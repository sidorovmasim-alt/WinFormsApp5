using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;

namespace WpfApp1
{
    public class ViewBase : Window
    {
        private bool isDialog;
        public IViewModel? BoundViewModel { get; private set; }

        /// <summary>
        /// Возникает после закрытия окна. Передаёт ссылку на закрытое окно.
        /// </summary>
        public event Action<ViewBase>? ViewClosed;

        /// <summary>
        /// Привязывает переданную ViewModel к окну через свойство DataContext.
        /// </summary>
        /// <param name="viewModel">Экземпляр ViewModel для данного окна.</param>
        public void BindViewModel(IViewModel viewModel)
        {
            BoundViewModel = viewModel;
            DataContext = viewModel;
        }

        /// <summary>
        /// Открывает окно в обычном (немодальном) режиме.
        /// </summary>
        public void ShowView()
        {
            isDialog = false;
            Show();
        }

        /// <summary>
        /// Открывает окно в модальном режиме и возвращает результат диалога.
        /// </summary>
        /// <returns>true, если пользователь подтвердил действие; иначе false.</returns>
        public bool ShowDialogView()
        {
            isDialog = true;
            bool? result = ShowDialog();
            return result == true;
        }

        /// <summary>
        /// Закрывает окно: для модального окна задаёт DialogResult,
        /// для обычного окна вызывает метод Close().
        /// </summary>
        /// <param name="dialogResult">Результат диалога для модального окна или null для обычного.</param>
        public void CloseView(bool? dialogResult = null)
        {
            if (isDialog)
            {
                DialogResult = dialogResult;
            }
            else
            {
                Close();
            }
        }

        /// <summary>
        /// Вызывается при закрытии окна и уведомляет подписчиков через событие ViewClosed.
        /// </summary>
        /// <param name="e">Аргументы события закрытия.</param>
        protected override void OnClosed(EventArgs e)
        {
            base.OnClosed(e);
            if (ViewClosed != null)
            {
                ViewClosed(this);
            }
        }
    }
}
