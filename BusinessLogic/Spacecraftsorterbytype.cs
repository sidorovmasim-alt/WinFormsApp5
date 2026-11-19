using ClassLibrary1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public class Spacecraftsorterbytype : Interfacesorter
    {
        public Spacecraftsorterbytype()
        {
        }

        /// <summary>
        /// Сортировка по типу.
        /// </summary>
        /// <param name="items">Коллекция аппаратов для сортировки.</param>
        /// <param name="ascending">Направление сортировки (true - по возрастанию, false - по убыванию).</param>
        /// <returns>Отсортированный список.</returns>
        public List<Spacecraft> Sort(IEnumerable<Spacecraft> items, bool ascending)
        {
            var list = items.ToList();

            if (ascending)
            {
                list.Sort((a, b) => a.Type.CompareTo(b.Type));
            }
            else
            {
                list.Sort((a, b) => b.Type.CompareTo(a.Type));
            }

            return list;
        }
    }
}
