using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Xml.Linq;
namespace Shared
{

    /// <summary>
    /// Объект для передачи данных (DTO) о космическом аппарате.
    /// Используется для связи ViewModel и View.
    /// Реализует INotifyPropertyChanged, чтобы WPF мог обновлять таблицу при изменении данных.
    /// </summary>
    public class SpacecraftDto: INotifyPropertyChanged
    {
        private string _name = null!;
        private DateOnly _startyear;
        private string _type = null!;
        private string _country = null!;
        /// <summary>Уникальный идентификатор аппарата.</summary>
        public int Id { get; set; }
        /// <summary>Имя аппарата.</summary>
        public string Name
        {
            get => _name;
            set { _name = value; OnPropertyChanged(); }
        }
        /// <summary>Дата запуска.</summary>
        public DateOnly Startyear
        {
            get => _startyear;
            set { _startyear = value; OnPropertyChanged(); }
        }
        /// <summary>Тип аппарата.</summary>
        public string Type
        {
            get => _type;
            set { _type = value; OnPropertyChanged(); }
        }
        /// <summary>Страна производитель.</summary>
        public string Country
        {
            get => _country;
            set { _country = value; OnPropertyChanged(); }
        }
        /// <summary>Событие, уведомляющее UI об изменении свойств.</summary>
        public event PropertyChangedEventHandler? PropertyChanged;
        /// <summary>
        /// Вызывает событие PropertyChanged для указанного свойства.
        /// </summary>
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
        {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
    }
    
    
}
