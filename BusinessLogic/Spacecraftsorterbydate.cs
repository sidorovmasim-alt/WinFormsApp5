using ClassLibrary1;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLogic
{
    public class Spacecraftsorterbydate : Interfacesorter
    {
        public Spacecraftsorterbydate() { }

        public List<Spacecraft> Sort(IEnumerable<Spacecraft> items, bool ascending)
        {
            var list = items.ToList();
            if (ascending)
                list.Sort((a, b) => a.Startyear.CompareTo(b.Startyear));
            else
                list.Sort((a, b) => b.Startyear.CompareTo(a.Startyear));
            return list;
        }

    }
}
