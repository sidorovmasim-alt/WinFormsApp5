using ClassLibrary1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    /// <summary>
    /// Класс содержащий метод фильтрации по стране
    /// </summary>
    public class Spacecraftfilterbycountry : Interfacefilter
    {
        public Spacecraftfilterbycountry()
        {
        }

        /// <summary>
        /// Фильтрует космические аппараты по стране производителю.
        /// </summary>
        /// <param name="items">Исходная коллекция аппаратов.</param>
        /// <param name="homeCountry">Страна производитель для фильтрации.</param>
        /// <returns>Список аппаратов, произведенных в указанной стране.</returns>
        public List<Spacecraft> Filter(IEnumerable<Spacecraft> items, string homeCountry)
        {
            var list = items.ToList();
            var filteredSpacecrafts = list.Where(p => p.Country == homeCountry).ToList();

            return filteredSpacecrafts;
        }
    }
}
