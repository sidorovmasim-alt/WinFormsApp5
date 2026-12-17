using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Tasks;
using Shared;


namespace ViewModel
{
    /// <summary>
    /// Базовый класс для всех ViewModel в приложении.
    /// Реализует интерфейс <see cref="IViewModel"/> и <see cref="INotifyPropertyChanged"/>.
    /// Предоставляет механизм уведомления View (WPF) об изменении свойств.
    /// </summary>
    public class ViewModelBase :  IViewModel 
    {
        public virtual string Title { get; set; } = "";
        /// <summary>
        /// Событие, возникающее при изменении значения свойства.
        /// WPF автоматически подписывается на него для обновления интерфейса (Binding).
        /// </summary>
        public event PropertyChangedEventHandler? PropertyChanged;
        /// <summary>
        /// Вызывает событие <see cref="PropertyChanged"/>, чтобы уведомить View об изменении свойства.
        /// </summary>
        /// <param name="propertyName">
        /// Имя изменившегося свойства. 
        /// Атрибут <see cref="CallerMemberName"/> позволяет не указывать его вручную — 
        /// компилятор автоматически подставит имя вызывающего свойства.
        /// </param>
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
}
