using ClassLibrary1;
using DataAccessLayer;
using DataAccessLayer.Repositories;
using System.Security.Cryptography.X509Certificates;

namespace BusinessLogic
{
    public class Logic: Interfacelogic
    {
        public IRepository<Spacecraft> _repository { get; set; }
        private readonly Interfacesorter _sorterByDate;
        private readonly Interfacesorter _sorterByType;
        private readonly Interfacefilter _filterByCountry;

        public Logic(
            IRepository<Spacecraft> repository,
            Interfacesorter sorterByDate,
            Interfacesorter sorterByType,
            Interfacefilter filterByCountry)
        {
            _repository = repository;
            _sorterByDate = sorterByDate;
            _sorterByType = sorterByType;
            _filterByCountry = filterByCountry;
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
        /// Метод проверяющий наличие объекта с нужным ID
        /// </summary>
        /// <param name="id"> Id для поиска</param>
        /// <returns></returns>
        public bool Exists(int id)
        {
            return _repository.ReadAll().Any(s => s.Id == id);
        }
        /// <summary>
        /// метод для получения списка всех объектов
        /// </summary>
        /// <returns></returns>
        public IEnumerable<Spacecraft> GetAllSpacecrafts()
        {
            return _repository.ReadAll();
        }
        /// <summary>
        /// Сортирует космические аппараты по дате запуска.
        /// </summary>
        /// <param name="ascending">направление сортировки (true)-по возростанию (false)- по убыанию</param>
        /// <returns></returns>
        public List<Spacecraft> SortByDate(bool ascending)
        {
            var items = _repository.ReadAll();
            return _sorterByDate.Sort(items, ascending);
        }
        /// <summary>
        /// Сортирует космические аппараты по их типу.
        /// </summary>
        /// <param name="ascending">направление сортировки (true)-по возростанию (false)- по убыанию</param>
        /// <returns></returns>
        public List<Spacecraft> SortByType(bool ascending)
        {
            var items = _repository.ReadAll();
            return _sorterByType.Sort(items, ascending);
        }
        /// <summary>
        /// Фильтрует космические аппараты по стране производителю.
        /// </summary>
        /// <param name="country">направление сортировки (true)-по возростанию (false)- по убыанию</param>
        /// <returns></returns>
        public List<Spacecraft> FilterByCountry(string country)
        {
            var items = _repository.ReadAll();
            return _filterByCountry.Filter(items, country);
        }

    }    
}
