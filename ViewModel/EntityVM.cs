using BusinessLogic;
using Shared;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace ViewModel
{
    /// <summary>
    /// ViewModel для главного экрана (EntityVM).
    /// Отвечает за связь между View (MainView) и бизнес-логикой (Interfacelogic).
    /// Реализует логику команд (добавление, удаление, обновление, сортировка, фильтрация).
    /// </summary>
    public class EntityVM : ViewModelBase
    {
        private readonly Interfacelogic _logic;
        private readonly VMManager _vmManager;
        private readonly IViewManager _viewManager;
        /// <summary>
        /// Коллекция космических аппаратов для отображения в DataGrid.
        /// Используется BindingList для автоматического обновления UI при изменении.
        /// </summary>
        public BindingList<SpacecraftDto> Spacecrafts { get; set; }

        private string _newName;
        /// <summary>
        /// Свойтсво , сообщающие об изменении имени
        /// </summary>

        public string NewName
        {
            get => _newName;
            
            set
            {
                _newName = value;
                OnPropertyChanged();

                // Вручную сообщаем команде, что условия могли измениться
                if (AddCommand is RelayCommand relayCmd)
                {
                    relayCmd.RaiseCanExecuteChanged();
                }
            }
        }
        private string _newCountry;
        /// <summary>
        /// Свойтсво , сообщающие об изменении страны
        /// </summary>
        public string NewCountry
        {
            get => _newCountry;
            set { _newCountry = value; OnPropertyChanged(); }
        }
        private string _newType;
        /// <summary>
        /// Свойтсво , сообщающие об изменении типа
        /// </summary>
        public string NewType
        {
            get => _newType;
            
            set
            {
                _newType = value;
                OnPropertyChanged();

                // Вручную сообщаем команде, что условия могли измениться
                if (AddCommand is RelayCommand relayCmd)
                {
                    relayCmd.RaiseCanExecuteChanged();
                }
            }

        }
        private DateTime _newDate;
        /// <summary>
        /// Свойтсво , сообщающие об изменении даты страрта
        /// </summary>
        public DateTime NewDate
        {
            get => _newDate;
            
            set
            {
                _newDate = value;
                OnPropertyChanged();

                // Вручную сообщаем команде, что условия могли измениться
                if (AddCommand is RelayCommand relayCmd)
                {
                    relayCmd.RaiseCanExecuteChanged();
                }
            }
        }

        private int _deleteId;
        /// <summary>
        /// Свойтсво , сообщающие об изменении поля Id для удаления
        /// </summary>
        public int DeleteId
        {
            get => _deleteId;
            set
            {
                _deleteId = value;
                OnPropertyChanged();

                // Вручную сообщаем команде, что условия могли измениться
                if (DeleteCommand is RelayCommand relayCmd)
                {
                    relayCmd.RaiseCanExecuteChanged();
                }
            }
        }
        private string _selectedFilterCountry;
        /// <summary>
        /// Свойтсво , сообщающие об изменении страны для фильтрации
        /// </summary>

        public string SelectedFilterCountry
        {
            get => _selectedFilterCountry;
            set
            {
                _selectedFilterCountry = value;
                OnPropertyChanged();
            }
        }
        private int _updateId;
        /// <summary>
        /// Свойтсво , сообщающие об изменении ИД для обновления данных
        /// </summary>
        public int UpdateId
        {
            get => _updateId;
            set
            {
                _updateId = value;
                OnPropertyChanged();

                // Вручную сообщаем команде, что условия могли измениться
                if (UpdateNameCommand is RelayCommand cmd1) cmd1.RaiseCanExecuteChanged();
                if (UpdateTypeCommand is RelayCommand cmd2) cmd2.RaiseCanExecuteChanged();
                if (UpdateDateCommand is RelayCommand cmd3) cmd3.RaiseCanExecuteChanged();
            }
        }
        /// <summary>
        /// Список доступных стран для выпадающих списков (ComboBox).
        /// </summary>
        public List<string> CountriesList { get; } = new List<string>
        {
            "Асашай", "СССР", "Россия", "Китай", "Индия", "Франция", "Япония", "Великобритания"
        };

        /// <summary>Команда добавления нового аппарата.</summary>
        public ICommand AddCommand { get; }

        /// <summary>Команда удаления аппарата по Id.</summary>
        public ICommand DeleteCommand { get; }

        /// <summary>Команда обновления имени.</summary>
        public ICommand UpdateNameCommand { get; }

        /// <summary>Команда обновления типа.</summary>
        public ICommand UpdateTypeCommand { get; }

        /// <summary>Команда обновления даты.</summary>
        public ICommand UpdateDateCommand { get; }

        /// <summary>Команда обновления (перезагрузки) списка.</summary>
        public ICommand ShowAllCommand { get; }

        /// <summary>Команда сортировки по дате (по возрастанию).</summary>
        public ICommand SortbyDateAscCommand { get; }

        /// <summary>Команда сортировки по дате (по убыванию).</summary>
        public ICommand SortbyDateDescCommand { get; }

        /// <summary>Команда сортировки по типу (по возрастанию).</summary>
        public ICommand SortbyTypeAscCommand { get; }

        /// <summary>Команда сортировки по типу (по убыванию).</summary>
        public ICommand SortbyTypeDescCommand { get; }

        /// <summary>Команда фильтрации по выбранной стране.</summary>
        public ICommand FilterByCountryCommand { get; }

        /// <summary>
        /// Конструктор ViewModel. Инициализирует команды и загружает начальные данные.
        /// </summary>
        /// <param name="logic">Ссылка на бизнес-логику.</param>
        /// <param name="viewManager">Менеджер для управления окнами (диалогами).</param>
        public EntityVM(Interfacelogic logic, IViewManager viewManager, VMManager vmManager)
        {
            _logic = logic;
            _viewManager = viewManager;
            _vmManager = vmManager;
            Spacecrafts = new BindingList<SpacecraftDto>();

            AddCommand = new RelayCommand(AddSpacecraft, () => !string.IsNullOrWhiteSpace(NewName));
            DeleteCommand = new RelayCommand(DeleteSpacecraft, () => DeleteId > 0);
            UpdateNameCommand = new RelayCommand(UpdateName, () => UpdateId > 0);
            UpdateTypeCommand = new RelayCommand(UpdateType, () => UpdateId > 0);
            UpdateDateCommand = new RelayCommand(UpdateDate, () => UpdateId > 0);
            ShowAllCommand = new RelayCommand(() => LoadData());
            SortbyDateAscCommand = new RelayCommand(() => LoadData(sortBy: "DateAsc"));
            SortbyDateDescCommand = new RelayCommand(() => LoadData(sortBy: "DateDesc"));
            SortbyTypeAscCommand = new RelayCommand(() => LoadData(sortBy: "TypeAsc"));
            SortbyTypeDescCommand = new RelayCommand(() => LoadData(sortBy: "TypeDesc"));
            FilterByCountryCommand = new RelayCommand(() => LoadData(filterCountry: SelectedFilterCountry));

            LoadData();
        }
        /// <summary>
        /// Добавляет новый аппарат в БД и обновляет таблицу.
        /// Очищает поля ввода после успешного добавления.
        /// </summary>
        private void AddSpacecraft()
        {


            DateOnly startDate = DateOnly.FromDateTime(NewDate);

            _logic.AddSpacecraft(NewName, startDate, NewType, NewCountry);

            NewName = string.Empty;
            NewType = string.Empty;
            NewCountry = string.Empty;
            // Сбрасываем дату на сегодняшнюю
            NewDate = DateTime.Now;
            LoadData();
        }
        /// <summary>
        /// Удаляет аппарат по введенному Id.
        /// Если Id не найден, показывает сообщение об ошибке.
        /// </summary>
        private void DeleteSpacecraft()
        {
            if (_logic.Exists(DeleteId))
            {
                _logic.DeleteSpaceraft(DeleteId);
                DeleteId = 0;
                LoadData();
            }
            else
            {
                _viewManager.ShowError("Аппарат с таким ID не найден");
            }
        }
        /// <summary>
        /// Открывает диалоговое окно для ввода нового имени и обновляет запись.
        /// </summary>
        private void UpdateName()
        {
            // Просим VMManager создать окно ввода и даем коллбэк на успешный ввод
            _vmManager.ShowInputDialog("Введите новое имя:", (newName) =>
            {
                _logic.UpdateName(UpdateId, newName);
                UpdateId = 0;
                LoadData();
            });
        }
        /// <summary>
        /// Открывает диалоговое окно для ввода нового типа и обновляет запись.
        /// </summary>
        private void UpdateType()
        {
            // Используем новый метод VMManager
            _vmManager.ShowInputDialog("Введите новый тип:", (newType) =>
            {
                _logic.UpdateType(UpdateId, newType);
                UpdateId = 0;
                LoadData();
            });
        }

        /// <summary>
        /// Открывает диалоговое окно для ввода новой даты и обновляет запись.
        /// Проверяет валидность формата даты.
        /// </summary>
        private void UpdateDate()
        {
            // Для даты передаем соответствующий текст подсказки
            _vmManager.ShowInputDialog("Введите новую дату (гггг-мм-дд):", (input) =>
            {
                // Внутри коллбэка проверяем и обновляем
                if (DateTime.TryParse(input, out DateTime parsedDateTime))
                {
                    DateOnly newDate = DateOnly.FromDateTime(parsedDateTime);
                    _logic.UpdateDate(UpdateId, newDate);
                    UpdateId = 0;
                    LoadData();
                }
                else
                {
                    _viewManager.ShowError("Неверный формат даты! Попробуйте 2024-12-31");
                }
            });
        }
        /// <summary>
        /// Загружает данные из бизнес-логики, применяет фильтрацию и сортировку,
        /// затем обновляет коллекцию Spacecrafts для отрисовки во View.
        /// </summary>
        /// <param name="sortBy">Критерий сортировки ("DateAsc", "DateDesc", "TypeAsc", "TypeDesc").</param>
        /// <param name="filterCountry">Страна для фильтрации (если null или пусто, фильтр не применяется).</param>
        private void LoadData(string? sortBy = null, string? filterCountry = null)
        {
            var models = _logic.GetAllSpacecrafts().AsQueryable();

            // 2. Фильтрация
            if (!string.IsNullOrWhiteSpace(filterCountry))
            {
                models = models.Where(m => m.Country == filterCountry);
            }

            // 3. Сортировка
            if (sortBy != null)
            {
                switch (sortBy)
                {
                    case "DateAsc":
                        models = models.OrderBy(m => m.Startyear);
                        break;
                    case "DateDesc":
                        models = models.OrderByDescending(m => m.Startyear);
                        break;
                    case "TypeAsc":
                        models = models.OrderBy(m => m.Type);
                        break;
                    case "TypeDesc":
                        models = models.OrderByDescending(m => m.Type);
                        break;
                }
            }

            
            Spacecrafts.Clear();
            foreach (var m in models.ToList())
            {
                Spacecrafts.Add(new SpacecraftDto
                {
                    Id = m.Id,
                    Name = m.Name,
                    Startyear = m.Startyear,
                    Type = m.Type,
                    Country = m.Country
                });
            }
        }


    }
}
