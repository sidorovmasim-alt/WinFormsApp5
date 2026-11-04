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
        List<Spacecraft> Sort(bool k);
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
        List<Spacecraft> Filter(string param);
    }
}
