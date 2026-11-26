using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Shared
{
    /// <summary>
    /// Интерфейс представления (View).
    /// Описывает контракт,для любой View.
    /// </summary>
    public interface IView
    {
        string SpacecraftName { get; }
        DateOnly StartDate { get; }
        string SpacecraftType { get; }
        string Country { get; }

        int DeleteId { get; }
        int UpdateId { get; }
        string FilterCountry { get; }
        string NewName { get; }
        string NewType { get; }
        DateOnly NewDate { get; }
        /// <summary>
        /// событие на нажатие кнопки добновления космического аппарата
        /// </summary>
        event Action AddSpacecraftClicked;
        /// <summary>
        /// Событие на нажатие кнопки удаление космического аппарата
        /// </summary>
        event Action DeleteSpacecraftClicked;
        /// <summary>
        ///  событие на нажатие кнопки обновления имени.
        /// </summary>
        event Action UpdateNameClicked;
        /// <summary>
        /// Событие на нажатие кнопки обновления типа
        /// </summary>
        event Action UpdateTypeClicked;
        /// <summary>
        /// событие на нажатие кнопки обновления даты.
        /// </summary>
        event Action UpdateDateClicked;
        /// <summary>
        /// Событие на нажатие кнопки сортировки по дате в возростающем порядке
        /// </summary>
        event Action SortByDateAscendingClicked;
        /// <summary>
        /// Событие на нажатие кнопки в убывающем порядке
        /// </summary>
        event Action SortByDateDesscendingClicked;
        /// <summary>
        /// Событие на нажатие кнопки сортирвки по типу в возростающем порядке
        /// </summary>
        event Action SortByTypeAscendingClicked;
        /// <summary>
        /// Событие на нажатие кнопки сортировки по типу в убывающем порядке.
        /// </summary>
        event Action SortByTypeDesscendingClicked;
        /// <summary>
        /// Событие на нажатие кнопки фильтрации по стране производителю.
        /// </summary>
        event Action FilterClicked;
        /// <summary>
        /// Событие на нажатие кнопки показать все объекты
        /// </summary>
        event Action ShowAllClicked;

        /// <summary>
        /// Отображает список космических аппаратов.
        /// Принимает коллекцию DTO-объектов, 
        /// </summary>
        /// <param name="spacecrafts">Список DTO для отрисовки.</param>
        void DisplaySpacecrafts(IEnumerable<SpacecraftDto> spacecrafts);
        /// <summary>
        /// Очищает поля ввода во View.
        /// </summary>
        void ClearInputs();
        /// <summary>
        /// Показывает пользователю сообщение.
        /// </summary>
        /// <param name="message">Текст сообщения.</param>
        void ShowMessage(string message);
        /// <summary>
        /// Запускает цикл работы View. 
        /// </summary>
        void Run();
    }
    /// <summary>
    /// Интерфейс, дополняющий IView, для консоли.
    /// </summary>
    public interface IConsoleView : IView
    {
        int SortChoice { get; }
    }
}
