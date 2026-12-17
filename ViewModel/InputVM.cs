using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using ViewModel;

namespace ViewModel
{
    /// <summary>
    /// ViewModel для диалогового окна ввода текстового значения.
    /// Используется для получения от пользователя новых данных (имени, типа, даты).
    /// </summary>
    public class InputVM : ViewModelBase
    {
        private readonly IViewManager _viewManager;
        /// <summary>
        /// конструктор InputViewModel
        /// </summary>
        /// <param name="viewManager"></param>
        public InputVM(IViewManager viewManager) { _viewManager = viewManager; }

        public string? Title { get; set; } = "Ввод данных";
        public string InputText { get; set; } = "";
        public bool DialogResult { get; private set; }
        /// <summary>
        /// событие успешного ввода
        /// </summary>
        public Action<string>? OnSuccess { get; set; }
        /// <summary>
        /// метод для подтверждения ввода
        /// </summary>
        public void Ok()
        {
            DialogResult = true;
            OnSuccess?.Invoke(InputText);
            _viewManager.CloseView(this, true);
        }
        /// <summary>
        /// метод для закрытия формы ввода
        /// </summary>
        public void Cancel()
        {
            DialogResult = false;
            _viewManager.CloseView(this, false);
        }
    }
}
