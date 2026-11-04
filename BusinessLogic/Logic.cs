using ClassLibrary1;
using DataAccessLayer;
using DataAccessLayer.Repositories;
using System.Security.Cryptography.X509Certificates;

namespace BusinessLogic
{
    public class Logic
    {
        public IRepository<Spacecraft> _repository { get; set; }
        public Logic(IRepository<Spacecraft> repository)
        {
            _repository = repository;
        }
        
        /// <summary>
        /// Добавляет в БД новый космический аппарат
        /// </summary>
        /// <param name="spacecraftName">имя аппарата</param>
        /// <param name="startdate">Дата запуска</param>
        /// <param name="spacecrafttype">Тип космического аппарата</param>
        /// <param name="country">Страна производитель
        public void AddSpacecraft(string spacecraftName, DateOnly startdate, string spacecrafttype, string country)
        {
            Spacecraft spacecraft = new Spacecraft()
            {
                Name = spacecraftName,
                Startyear = startdate,
                Type = spacecrafttype,
                Country = country,
                //Id= Fid,

            };
            _repository.Create(spacecraft);
            //Spacecrafts.Add(spacecraft);
            //Fid += 1;
        }
        /// <summary>
        /// Выводит список всех космических аппоратов
        /// </summary>
        /// <returns>строка </returns>
        public string GetAll()
        {
            string s = "";
            foreach (Spacecraft spacecraft in _repository.ReadAll())
            {
                s += "Id: " + spacecraft.Id + ", Назване: " + spacecraft.Name + ", Дата запуска: " + spacecraft.Startyear + ", тип аппарата: " + spacecraft.Type + ", страна производитель: " + spacecraft.Country + " \n";
            }
            return s;
        }
        /// <summary>
        /// Удаляет космический аппарат из БД по его Id
        /// </summary>
        /// <param name="idtodel">Id космического аппарата для удаления</param>
        public void DeleteSpaceraft(int idtodel)
        {
            Spacecraft todel = _repository.ReadById(idtodel);
            if (todel != null)
            {
                _repository.Delete(todel);
            }
            else { Console.WriteLine("Такого объекта нет"); }

        }
        /// <summary>
        /// Обновление имени у аппарата
        /// </summary>
        /// <param name="Idtochange">текущие Id для поиска</param>
        /// <param name="newname">новое имя</param>
        public void UpdateName(int Idtochange, string newname)
        {
            var tochange = _repository.ReadById(Idtochange);
            if (tochange != null)
            {
                tochange.Name = newname;
                _repository.Update(tochange);
            }
        }
        /// <summary>
        /// Обновление даты запуска
        /// </summary>
        /// <param name="Idtochange">текущие id для поиска</param>
        /// <param name="newdate">новая дата старта</param>
        public void UpdateDate(int Idtochange, DateOnly newdate)
        {
            Spacecraft tochange = _repository.ReadById(Idtochange);
            if (tochange != null)
            {
                tochange.Startyear = newdate;
                _repository.Update(tochange);
            }
        }
        /// <summary>
        /// Обновление типа космического аппарата
        /// </summary>
        /// <param name="Idtochange">текущие Id для поиска</param>
        /// <param name="newtype">новый тип</param>
        public void UpdateType(int Idtochange, string newtype)
        {
            Spacecraft tochange = _repository.ReadById(Idtochange);
            if (tochange != null)
            {
                tochange.Type = newtype;
                _repository.Update(tochange);
            }
        }
        /// <summary>
        /// метод для получения списка всех объектов
        /// </summary>
        /// <returns></returns>
        public IEnumerable<Spacecraft> GetAllSpacecrafts()
        {
            return _repository.ReadAll();
        }


    }
    /// <summary>
    /// классс содержащий метод сортировки по году старта
    /// </summary>
    public class Spacecraftsorterbydate : Interfacesorter
    {
        Logic logic;
        public Spacecraftsorterbydate(Logic log)
        {
            logic = log;
        }
        /// <summary>
        /// Сортировка по дате
        /// </summary>
        /// <param name="k">параметр определяющий направление сортировки (true)-по возростанию (false)- по убыанию</param>
        public List<Spacecraft> Sort(bool k)
        {
            var list = logic.GetAllSpacecrafts().ToList(); ;

            if (k == true)
            {
                list.Sort((a, b) => a.Startyear.CompareTo(b.Startyear));
            }
            else if (k == false)
            {
                list.Sort((a, b) => b.Startyear.CompareTo(a.Startyear));
            }
            return list;
        }

    }
    /// <summary>
    /// Класс содержащий метод фильтрации по стране
    /// </summary>
    public class Spacecraftfilterbycountry : Interfacefilter
    {
        public Logic logic;
        public Spacecraftfilterbycountry(Logic log)
        {
            logic = log;
        }
        /// <summary>
        /// Фильтрует космические аппараты по стране производителю
        /// </summary>
        /// <param name="HomeCountry">Страна производитель</param>
        /// <returns>Возвращает список космических аппартов произведённых в одной стране</returns>
        public List<Spacecraft> Filter(string HomeCountry)
        {
            var list = logic.GetAllSpacecrafts().ToList(); ;


            var One_country_Spacecraft = list.Where(p => p.Country == HomeCountry).ToList();

            return One_country_Spacecraft;
        }
    }
    /// <summary>
    /// Класс содержащий етод сортировки по типу
    /// </summary>
    public class Spacecraftsorterbytype : Interfacesorter
    {
        Logic logic;
        public Spacecraftsorterbytype(Logic log)
        {
            logic = log;
        }
        /// <summary>
        /// Сортировка по типу
        /// </summary>
        /// <param name="k">параметр определяющий направление сортировки (true)-по возростанию (false)- по убыанию</param>
        public List<Spacecraft> Sort(bool k)
        {
            var list = logic.GetAllSpacecrafts().ToList(); ;

            if (k == true)
            {
                list.Sort((a, b) => a.Type.CompareTo(b.Type));
            }
            else if (k == false)
            {
                list.Sort((a, b) => b.Type.CompareTo(a.Type));
            }
            return list;
        }
    }
}
