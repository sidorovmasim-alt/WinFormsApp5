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
        event Action AddSpacecraftClicked;
        event Action DeleteSpacecraftClicked;
        event Action UpdateNameClicked;
        event Action UpdateTypeClicked;
        event Action UpdateDateClicked;
        event Action SortByDateAscendingClicked;
        event Action SortByDateDesscendingClicked;
        event Action SortByTypeAscendingClicked;
        event Action SortByTypeDesscendingClicked;
        event Action FilterClicked;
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
