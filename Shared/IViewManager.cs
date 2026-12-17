using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    public interface IViewManager
    {
        /// <summary>
        /// Создаёт и открывает главное окно, привязывая к нему переданную ViewModel.
        /// </summary>
        /// <param name="viewModel">Главная ViewModel приложения.</param>

        //void ShowView(IViewModel viewModel, bool modal);

        /// <summary>
        /// Закрывает окно, связанное с указанной ViewModel.
        /// </summary>
        /// <param name="viewModel">ViewModel закрываемого окна.</param>
        /// <param name="dialogResult">Результат диалога для модального окна или null для обычного.</param>
        void CloseView(IViewModel viewModel, bool? dialogResult = null);

        /// <summary>
        /// Показывает пользователю информационное сообщение.
        /// </summary>
        /// <param name="message">Текст сообщения.</param>
        void ShowMessage(string message);

        /// <summary>
        /// Показывает пользователю сообщение об ошибке.
        /// </summary>
        /// <param name="message">Текст сообщения об ошибке.</param>
        void ShowError(string message);
    }
}
