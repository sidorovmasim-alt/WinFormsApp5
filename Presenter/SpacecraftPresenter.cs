using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared;
using IView = Shared.IView;
using BusinessLogic;
using ClassLibrary1;

namespace Presenter
{
    /// <summary>
    /// Презентер для управления космическими аппаратами (MVP).
    /// Связывает IView  и Model/BusinessLogic. 
    /// Реагирует на события View, вызывает бизнес-логику и обновляет View через DTO.
    /// </summary>
    public class SpacecraftPresenter
    {
        private readonly IView _view;
        private readonly Interfacelogic _logic;
        
        /// <summary>
        /// Инициализирует презентер, подписываясь на все события View.
        /// </summary>
        /// <param name="view">Представление (форма или консоль), реализующее IView.</param>
        /// <param name="logic">Бизнес-логика приложения.</param>
        public SpacecraftPresenter(IView view, Interfacelogic logic)
        {
            _view = view;
            _logic = logic;

            _view.AddSpacecraftClicked += OnAdd;
            _view.DeleteSpacecraftClicked += OnDelete;
            _view.UpdateNameClicked += OnUpdateName;
            _view.UpdateTypeClicked += OnUpdateType;
            _view.UpdateDateClicked += OnUpdateDate;
            _view.SortByDateAscendingClicked += OnSortByDateAscending;
            _view.SortByDateDesscendingClicked += OnSortByDateDescending;
            _view.SortByTypeAscendingClicked += OnSortByTypeAscending;
            _view.SortByTypeDesscendingClicked += OnSortByTypeDescending;
            _view.FilterClicked += OnFilter;
            _view.ShowAllClicked += OnShowAll;
        }
        /// <summary>
        /// Обработчик добавления нового космического аппарата.
        /// Берет данные из View, вызывает бизнес-логику, очищает поля и обновляет список.
        /// </summary>
        private void OnAdd()
        {
            _logic.AddSpacecraft(_view.SpacecraftName, _view.StartDate, _view.SpacecraftType, _view.Country);
            _view.ClearInputs();
            _view.ShowMessage("Добавлено!");
            OnShowAll();
        }
        /// <summary>
        /// Обработчик отображения всех аппаратов.
        /// Получает доменные модели, конвертирует их в DTO и передает во View.
        /// </summary>
        private void OnShowAll()
        {
            
            var models = _logic.GetAllSpacecrafts();
            var dtos = models.Select(m => new SpacecraftDto
            {
                Id = m.Id,
                Name = m.Name,
                Startyear = m.Startyear,
                Type = m.Type,
                Country = m.Country
            }).ToList();
            _view.DisplaySpacecrafts(dtos);
        }
        /// <summary>
        /// Обработчик удаления аппарата.
        /// Проверяет существование по Id, затем вызывает удаление в бизнес-логике.
        /// </summary>
        private void OnDelete()
        {
            if (!_logic.Exists(_view.DeleteId))
            {
                _view.ShowMessage($"Аппарата с Id={_view.DeleteId} не существует.");
                return;
            }
            _logic.DeleteSpaceraft(_view.DeleteId);
            OnShowAll();
        }
        /// <summary>
        /// Обработчик обновления имени аппарата.
        /// Проверяет корректность ввода (Id и новое имя) перед вызовом бизнес-логики.
        /// </summary>
        private void OnUpdateName()
        {
            if (_view.UpdateId > 0 && !string.IsNullOrWhiteSpace(_view.NewName))
            {
                _logic.UpdateName(_view.UpdateId, _view.NewName);
                _view.ClearInputs();
                OnShowAll();
            }
            else
            {
                _view.ShowMessage("Введите корректный ID и новое имя");
            }
        }
        /// <summary>
        /// Обработчик обновления типа аппарата.
        /// Проверяет корректность ввода (Id и новый тип) перед вызовом бизнес-логики.
        /// </summary>
        private void OnUpdateType()
        {
            if (_view.UpdateId > 0 && !string.IsNullOrWhiteSpace(_view.NewType))
            {
                _logic.UpdateType(_view.UpdateId, _view.NewType);
                _view.ClearInputs();
                OnShowAll();
            }
            else
            {
                _view.ShowMessage("Введите корректный ID и новый тип");
            }
        }
        /// <summary>
        /// Обработчик обновления даты запуска.
        /// Проверяет существование записи и корректность Id перед вызовом бизнес-логики.
        /// </summary>
        private void OnUpdateDate()
        {
            if (!_logic.Exists(_view.UpdateId))
            {
                _view.ShowMessage("Аппарат с таким ID не найден.");
                return;
            }
            if (_view.UpdateId > 0)
            {
                _logic.UpdateDate(_view.UpdateId, _view.NewDate);
                _view.ClearInputs();
                OnShowAll();
            }
            else
            {
                _view.ShowMessage("Введите корректный ID для обновления даты");
            }
        }
        /// <summary>
        /// Обработчик сортировки по дате (по возрастанию).
        /// </summary>
        private void OnSortByDateAscending()
        {
            var models = _logic.SortByDate(true);
            UpdateView(models);
        }
        /// <summary>
        /// Обработчик сортировки по дате (по убыванию).
        /// </summary>
        private void OnSortByDateDescending()
        {
            var models = _logic.SortByDate(false);
            UpdateView(models);
        }
        /// <summary>
        /// Обработчик сортировки по типу (по возрастанию).
        /// </summary>
        private void OnSortByTypeAscending()
        {
            var models = _logic.SortByType(true);
            UpdateView(models);
        }
        /// <summary>
        /// Обработчик сортировки по типу (по убыванию).
        /// </summary>
        private void OnSortByTypeDescending()
        {
            var models = _logic.SortByType(false);
            UpdateView(models);
        }
        /// <summary>
        /// Выполняет фильтрацию по стране.
        /// </summary>
        private void OnFilter()
        {
            var models = _logic.FilterByCountry(_view.FilterCountry);
            UpdateView(models);
        }
        /// <summary>
        /// Вспомогательный метод для обновления View.
        /// Конвертирует доменные модели в DTO и передает их в View для отрисовки.
        /// </summary>
        /// <param name="models">Коллекция доменных моделей.</param>
        private void UpdateView(IEnumerable<Spacecraft> models)
        {
            var dtos = models.Select(m => new SpacecraftDto
            {
                Id = m.Id,
                Name = m.Name,
                Startyear = m.Startyear,
                Type = m.Type,
                Country = m.Country
            }).ToList();

            _view.DisplaySpacecrafts(dtos);
        }
    }
}
