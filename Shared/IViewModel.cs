using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    /// <summary>
    /// Базовый интерфейс для всех ViewModel в приложении.
    /// Наследует INotifyPropertyChanged для поддержки привязки данных (Binding) в WPF.
    /// Служит маркером, позволяющим менеджерам (VMManager, ViewManager) работать с любыми ViewModel.
    /// </summary>
    public interface IViewModel : INotifyPropertyChanged
    {
        string? Title { get; }
    }
}
