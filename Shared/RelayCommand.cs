using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;
using System.Windows.Input;

namespace Shared
{
    /// <summary>
    /// Базовая реализация интерфейса <see cref="ICommand"/> для команд, не принимающих параметров.
    /// Используется для привязки действий (например, нажатий на кнопки) к методам во ViewModel.
    /// </summary>
    public class RelayCommand : ICommand
    {
        private readonly Action _execute;
        private readonly Func<bool>? _canExecute;
        /// <summary>
        /// Событие, возникающее при изменении условий выполнения команды (CanExecute).
        /// WPF автоматически опрашивает его, чтобы включать или отключать кнопки.
        /// </summary>
        public event EventHandler? CanExecuteChanged;
        /// <summary>
        /// Конструктор команды без параметров.
        /// </summary>
        /// <param name="execute">Действие, выполняемое при нажатии (без параметров).</param>
        /// <param name="canExecute">Условие, при котором команда доступна (кнопка активна). Если null, команда всегда доступна.</param>
        public RelayCommand(Action execute, Func<bool>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }
        /// <summary>
        /// Проверяет, может ли команда выполняться.
        /// </summary>
        public bool CanExecute(object? parameter) => _canExecute?.Invoke() ?? true;
        /// <summary>
        /// Выполняет команду.
        /// </summary>
        public void Execute(object? parameter) => _execute();
        /// <summary>
        /// Принудительно вызывает событие <see cref="CanExecuteChanged"/>.
        /// Необходимо вызывать вручную (например, в сеттерах свойств), если изменились условия CanExecute.
        /// </summary>
        public void RaiseCanExecuteChanged()
        {
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }

    /// <summary>
    /// Строго типизированная реализация ICommand для команд с параметром типа T.
    /// </summary>
    /// <typeparam name="T">Тип параметра команды.</typeparam>
    public class RelayCommand<T> : ICommand
    {
        private readonly Action<T> _execute;
        private readonly Func<T, bool>? _canExecute;
        /// <summary>
        /// Событие, возникающее при изменении условий выполнения команды.
        /// </summary>

        public event EventHandler? CanExecuteChanged;
        /// <summary>
        /// Конструктор команды с параметром типа <typeparamref name="T"/>.
        /// </summary>
        /// <param name="execute">Действие, принимающее параметр.</param>
        /// <param name="canExecute">Условие выполнения, принимающее параметр.</param>
        public RelayCommand(Action<T> execute, Func<T, bool>? canExecute = null)
        {
            _execute = execute ?? throw new ArgumentNullException(nameof(execute));
            _canExecute = canExecute;
        }
        /// <summary>
        /// Проверяет, может ли команда выполняться с переданным параметром.
        /// </summary>
        public bool CanExecute(object? parameter)
        {
            // Если параметр не передан, используем значение по умолчанию для T
            if (parameter == null && typeof(T).IsValueType)
                return _canExecute?.Invoke(default!) ?? true;

            // Приводим object к T (это неизбежно из-за контракта ICommand)
            return _canExecute?.Invoke((T)parameter!) ?? true;
        }
        /// <summary>
        /// Выполняет команду с переданным параметром.
        /// </summary>
        public void Execute(object? parameter)
        {
            if (parameter == null && typeof(T).IsValueType)
                _execute(default!);
            else
                _execute((T)parameter!);
        }
        /// <summary>
        /// Принудительно вызывает событие <see cref="CanExecuteChanged"/>.
        /// </summary>
        public void RaiseCanExecuteChanged()
        {
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}
