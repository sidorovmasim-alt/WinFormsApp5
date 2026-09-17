using ClassLibrary1;

namespace BusinessLogic
{
    public class Logic
    {
        public List<Spacecraft> Spacecrafts = new List<Spacecraft>();

        /// <summary>
        /// Добавляет в список новый космический аппарат
        /// </summary>
        /// <param name="spacecraftName">имя аппарата</param>
        /// <param name="startdate">Дата запуска</param>
        /// <param name="spacecrafttype">Тип космического аппарата</param>
        public void addSpacecraft(string spacecraftName, DateOnly startdate, string spacecrafttype)
        {
            Spacecraft spacecraft = new Spacecraft()
            {
                name = spacecraftName,
                startyear = startdate,
                type = spacecrafttype
            };
            Spacecrafts.Add(spacecraft);
        }
        /// <summary>
        /// Выводит список всех космических аппоратов
        /// </summary>
        /// <returns></returns>
        public string Getall()
        {
            string s = "";
            foreach (Spacecraft spacecraft in Spacecrafts)
            {
                s += "// "+spacecraft.name + ", " + spacecraft.startyear + ", " + spacecraft.type + "//   \n";
            }
            return s;
        }
        /// <summary>
        /// Удаляет из списка космический аппарат
        /// </summary>
        /// <param name="Spacename">имя аппарат который нужно удалить</param>
        public void DeleteCraft(string Spacename)
        {
            Spacecraft todel = Spacecrafts.FirstOrDefault(p => p.name == Spacename);
            if (todel != null)
            {
                Spacecrafts.Remove(todel);
            }
            else { Console.WriteLine("Такого объекта нет"); }

        }
        /// <summary>
        /// Обновление имени у аппарата
        /// </summary>
        /// <param name="Spacename">текущие имя для поиска</param>
        /// <param name="newname">новое имя</param>
        public void Updatename(string Spacename, string newname)
        {
            Spacecraft tochange = Spacecrafts.FirstOrDefault(p => p.name == Spacename);
            if (tochange != null)
            {
                tochange.name = newname;
            }
        }
        /// <summary>
        /// Обновление даты запуска
        /// </summary>
        /// <param name="Spacename">текущие имя для поиска</param>
        /// <param name="newdate">новая дата старта</param>
        public void Updatedate(string Spacename, DateOnly newdate)
        {
            Spacecraft tochange = Spacecrafts.FirstOrDefault(p => p.name == Spacename);
            if (tochange != null)
            {
                tochange.startyear = newdate;
            }
        }
        /// <summary>
        /// Обновление типа космического аппарата
        /// </summary>
        /// <param name="Spacename">текущие имя для поиска</param>
        /// <param name="newtype">новый тип</param>
        public void Updatetype(string Spacename, string newtype)
        {
            Spacecraft tochange = Spacecrafts.FirstOrDefault(p => p.name == Spacename);
            if (tochange != null)
            {
                tochange.type = newtype;
            }
        }
        /// <summary>
        /// Сортировка по дате
        /// </summary>
        /// <param name="k">параметр определяющий направление сортировки (true)-по возростанию (false)- по убыанию</param>
        public void SortonDate(bool k)
        {
            if (k == true)
            {
                Spacecrafts.Sort((a, b) => a.startyear.CompareTo(b.startyear));
            }
            else if (k == false)
            {
                Spacecrafts.Sort((a, b) => b.startyear.CompareTo(a.startyear));
            }
        }
        /// <summary>
        /// Сортировка по типу
        /// </summary>
        /// <param name="k">параметр определяющий направление сортировки (true)-по возростанию (false)- по убыанию</param>
        public void Sortontype(bool k)
        {
            if (k == true)
            {
                Spacecrafts.Sort((a, b) => a.type.CompareTo(b.type));
            }
            else if (k == false)
            {
                Spacecrafts.Sort((a, b) => b.type.CompareTo(a.type));
            }
        }
    }
}
