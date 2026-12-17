using BusinessLogic;
using Ninject;
using Shared;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ViewModel
{
    /// <summary>
    /// Менеджер ViewModel (VMManager).
    /// Отвечает за создание ViewModel и внедрение в них зависимостей (Бизнес-логики и ViewManager).
    /// </summary>
    public class VMManager
    {
        private readonly IKernel _kernel;
        private readonly IViewManager _viewManager;

        /// <summary>
        /// Событие, возникающее, когда ViewModel готова к отображению.
        /// На него подписывается ViewManager, чтобы показать соответствующее окно.
        /// </summary>
        public event Action<ViewModelBase> OnViewModelReady;

        /// <summary>
        /// Конструктор менеджера ViewModel.
        /// </summary>
        /// <param name="kernel">IoC-контейнер Ninject для получения бизнес-логики.</param>
        /// <param name="viewManager">Менеджер представлений (для передачи его в ViewModel).</param>
        public VMManager(IKernel kernel, IViewManager viewManager)
        {
            _kernel = kernel;
            _viewManager = viewManager;
        }
        /// <summary>
        /// Запускает приложение: создает главную ViewModel (EntityVM), 
        /// внедряя в нее зависимости, и сигнализирует о ее готовности.
        /// </summary>
        public void Start()
        {
            var logic = _kernel.Get<Interfacelogic>();

            // ВАЖНО: Передаем this (VMManager), так как EntityVM теперь требует его в конструкторе
            var mainVM = new EntityVM(logic, _viewManager, this);

            OnViewModelReady?.Invoke(mainVM);
        }

        /// <summary>
        /// Создает InputVM и уведомляет ViewManager о необходимости показать окно.
        /// </summary>
        public void ShowInputDialog(string promptText, Action<string> onSuccess)
        {
            // ВАЖНО: Передаем _viewManager в конструктор InputVM, так как он его требует
            var inputVM = new InputVM(_viewManager);

            // Настраиваем свойства
            inputVM.Title = promptText; // Используем Title вместо PromptText
            inputVM.OnSuccess = onSuccess; // Передаем коллбэк

            OnViewModelReady?.Invoke(inputVM);
        }
    }
}
