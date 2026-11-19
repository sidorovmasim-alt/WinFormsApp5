using ClassLibrary1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    
    /// <summary>
    /// Интерфейс для сортировки
    /// </summary>

    public interface Interfacesorter
    {
        /// <summary>
        /// Метод сортировки
        /// </summary>
        /// <param name="k"> направление сортировки (true)-по возростанию (false)- по убыанию</param>
        /// <returns></returns>
        List<Spacecraft> Sort(IEnumerable<Spacecraft> items, bool k);
    }
    /// <summary>
    /// Интерфейс для фильтрации по определённым параметрам
    /// </summary>
    public interface Interfacefilter
    {
        /// <summary>
        /// Метод фильтрации
        /// </summary>
        /// <param name="param">Параметр для фильтрации</param>
        /// <returns></returns>
        List<Spacecraft> Filter(IEnumerable<Spacecraft> items,string param);
    }
    /// <summary>
    /// Интерфейс для CRUD операций
    /// </summary>
    public interface Interfacelogic
    {
        /// <summary>
        /// Добавляет в БД новый космический аппарат.
        /// </summary>
        /// <param name="spacecraftName">Имя аппарата.</param>
        /// <param name="startdate">Дата запуска.</param>
        /// <param name="spacecrafttype">Тип космического аппарата.</param>
        /// <param name="country">Страна производитель.</param>
        void AddSpacecraft(string spacecraftName, DateOnly startdate, string spacecrafttype, string country);
        /// <summary>
        /// Выводит список всех космических аппаратов в виде отформатированной строки.
        /// </summary>
        /// <returns>Строка, содержащая список всех аппаратов (Id, Название, Дата, Тип, Страна).</returns>
        string GetAll();
        /// <summary>
        /// Удаляет космический аппарат из БД по его Id.
        /// </summary>
        /// <param name="idtodel">Id космического аппарата для удаления.</param>
        void DeleteSpaceraft(int idtodel);
        /// <summary>
        /// Обновляет имя космического аппарата.
        /// </summary>
        /// <param name="Idtochange">Id аппарата для поиска.</param>
        /// <param name="newname">Новое имя аппарата.</param>
        void UpdateName(int Idtochange, string newname);
        /// <summary>
        /// Обновляет дату запуска космического аппарата.
        /// </summary>
        /// <param name="Idtochange">Id аппарата для поиска.</param>
        /// <param name="newdate">Новая дата запуска.</param>
        void UpdateDate(int Idtochange, DateOnly newdate);
        /// <summary>
        /// Обновляет тип космического аппарата.
        /// </summary>
        /// <param name="Idtochange">Id аппарата для поиска.</param>
        /// <param name="newtype">Новый тип аппарата.</param>
        void UpdateType(int Idtochange, string newtype);
        /// <summary>
        /// Возвращает коллекцию всех космических аппаратов из репозитория.
        /// Используется для дальнейшей обработки (например, сортировки или фильтрации).
        /// </summary>
        /// <returns>Коллекция объектов <see cref="Spacecraft"/>.</returns>
        IEnumerable<Spacecraft> GetAllSpacecrafts();
        /// <summary>
        /// Сортирует список космических аппаратов по дате запуска.
        
        /// </summary>
        /// <param name="ascending"> направление сортировки (true)-по возростанию (false)- по убыанию </param>
        /// <returns></returns>
        List<Spacecraft> SortByDate(bool ascending);
        /// <summary>
        /// Сортирует список космических аппаратов по их типу (в алфавитном порядке).
        /// </summary>
        /// <param name="ascending">направление сортировки (true)-по возростанию (false)- по убыанию</param>
        /// <returns></returns>
        List<Spacecraft> SortByType(bool ascending);
        /// <summary>
        /// Фильтрует список космических аппаратов по стране производителю.
        /// </summary>
        /// <param name="country">Страна производитель</param>
        /// <returns></returns>
        List<Spacecraft> FilterByCountry(string country);
        /// <summary>
        /// Проверяет, существует ли космический аппарат с указанным Id.
        /// </summary>
        /// <param name="id"></param>
        /// <returns></returns>
        bool Exists(int id);
    }
}
