using BusinessLogic;
using ClassLibrary1;
using DataAccessLayer;
using DataAccessLayer.Repositories;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Ninject;
using System.Data;
using System.Xml.Linq;
using static BusinessLogic.Logic;

namespace ConsoleApp1
{
    internal class Program
    {
        //Spacecraftsorter spacecraftsorter1;
        //Spacecraftfilter spacecraftfilter;
        ////private const string ConnectionString =

        ////    "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\tanya\\source\\repos\\WinFormsApp5\\DataAccessLayer\\DataAccessLayer.mdf;Integrated Security=True";
        //static IKernel ninjectKernel = new StandardKernel(new SimpleConfigModule());
        //static Logic logic = ninjectKernel.Get<Logic>();

        static void Main(string[] args)
        {
            IKernel ninjectKernel = new StandardKernel(new SimpleConfigModule());

            // Ninject сам внедрит Logic в конструкторы этих классов
            Logic logic = ninjectKernel.Get<Logic>();
            Interfacesorter spacecraftsorterbytype = ninjectKernel.Get<Interfacesorter>("ByType");
            Interfacesorter spacecraftsorterbydate = ninjectKernel.Get<Interfacesorter>("ByDate");
            Interfacefilter spacecraftfilter = ninjectKernel.Get <Interfacefilter>("ByContry");
            //Console.WriteLine("Выберите сценарий работы с СУБД:");
            //Console.WriteLine("1 - Entity Framework");
            //Console.WriteLine("2 - Dapper");

            //IRepository<Spacecraft> repo;
            //string scenario = Console.ReadLine();

            //if (scenario == "1")
            //{
            //    var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(ConnectionString).Options;

            //    repo = new EntityRepository<Spacecraft>(new AppDbContext(options));
            //    Console.WriteLine("Выбран сценарий EF.\n");
            //}
            //else
            //{
            //    repo = new DapperRepository<Spacecraft>(ConnectionString, "Spacecrafts");
            //    Console.WriteLine("Выбран сценарий Dapper.\n");
            //}
            //IKernel ninjectKernel = new StandardKernel(new SimpleConfigModule());

            //// 2. Получаем готовый экземпляр Logic (Ninject сам создаст репозиторий и засунет его в конструктор)
            //Logic logic = ninjectKernel.Get<Logic>();

            //Logic logic = new Logic();
            string Menu = "Меню (введите номер действия): \n1.Добавить космический аппарат.\n2.Вывести все космические аппараты\n3.Удалить космический аппарат.\n4.Обновить имя.\n5.Обновить дату старта.\n6.Обновить тип.\n7.Сортировать\n8. Фильтровать по стране.";
            Console.WriteLine(Menu);
            //logic.Spacecrafts.Add(new Spacecraft {Id= 1, Name = "Falcon 9", Startyear = new DateOnly(2010, 6, 4), Type = "Ракета-носитель", Country = "Асашай" });
            //logic.Spacecrafts.Add(new Spacecraft {Id= 2, Name = "Союз 7", Startyear = new DateOnly(1988, 7, 16), Type = "Космический корабль", Country = "СССР" });
            //logic.Spacecrafts.Add(new Spacecraft {Id = 3, Name = "Voyager 1", Startyear = new DateOnly(1977, 9, 5), Type = "Зонд" , Country = "Асашай" });
            //logic.Spacecrafts.Add(new Spacecraft {Id = 4, Name = "Hubble", Startyear = new DateOnly(1990, 4, 24), Type = "Телескоп", Country = "Асашай" });
            //logic.Spacecrafts.Add(new Spacecraft {Id = 5, Name = "Curiosity", Startyear = new DateOnly(2011, 11, 26), Type = "Марсоход", Country = "Асашай" });
            //logic.Fid = 6;
            while (true)
            {
                string input = Console.ReadLine();
                if (int.TryParse(input, out int i))
                {
                    if (i >= 1 && i <= 8)
                    {

                    }
                    else { Console.WriteLine("Введите число в допустимом диапозоне"); }
                }
                else { Console.WriteLine("Невернный формат ввода"); }
                switch (i)
                {
                    case 1:
                            
                            Console.WriteLine("Введите название космического аппарата.");
                            string name = Console.ReadLine();
                            Console.WriteLine("Введите дату запуска космического аппарата.");
                            DateOnly startdate;
                        string country = "";
                            do
                            {
                                
                                string input1 = Console.ReadLine();

                                if (DateOnly.TryParse(input1, out startdate))
                                {
                                    //startdate = DateOnly.Parse(input);
                                    break;
                                }
                                else
                                {
                                    Console.WriteLine("Неверный формат даты!");
                                    Console.WriteLine("Введите дату запуска космического аппарата ещё раз.");
                                }

                            }
                            while(true);
                            Console.WriteLine("Введите тип космического аппарата.");
                            string type = Console.ReadLine();
                        Console.WriteLine("Выберите из списка страну производителя");
                        Console.WriteLine("1. Асашай\n2. СССР\n3. Россия\n4. Китай\n5. Индия\n6. Франция\n7. Япония\n8. Великобритания");
                        do
                        {
                            string input9 = Console.ReadLine();
                            if (int.TryParse(input9, out int c))
                            {
                                if (c >= 1 && c <= 8)
                                {
                                    switch (c)
                                    {
                                        case 1: country = "Асашай"; break;
                                        case 2: country = "СССР"; break;
                                        case 3: country = "Россия"; break;
                                        case 4: country = "Китай"; break;
                                        case 5: country = "Индия"; break;
                                        case 6: country = "Франция"; break;
                                        case 7: country = "Япония"; break;
                                        case 8: country = "Великобритания"; break;
                                        default: country = ""; break; 
                                    }
                                    break; 
                                }
                                else { Console.WriteLine("Введите число в допустимом диапозоне"); }
                            }
                            else { Console.WriteLine("Невернный формат ввода"); }

                        }
                        while (true);
                        logic.AddSpacecraft(name, startdate, type, country);
                        Console.WriteLine("Космический аппарат добавлен");
                        //Console.WriteLine(logic.Getall());
                        Console.WriteLine("Введите любой символ что бы закрыть");
                        Console.ReadKey();
                        Console.Clear();
                        Console.WriteLine(Menu);
                        break;
                    case 2:
                    
                            Console.WriteLine(logic.GetAll());
                        Console.WriteLine("Введите любой символ что бы закрыть");
                        Console.ReadKey();
                        Console.Clear();
                        Console.WriteLine(Menu);
                        break;
                    case 3:
                        Console.WriteLine(logic.GetAll());
                        Console.WriteLine("Введите Id аппрата для удаления");
                        int idtodel = 0;        
                        
                        

                        do
                        {
                            string input2 = Console.ReadLine();

                            if (int.TryParse(input2, out idtodel))
                            {
                                bool exists = logic._repository.ReadAll().Any(s => s.Id == idtodel);
                                if (exists!)
                                {
                                    break;
                                }
                                else
                                {
                                    Console.WriteLine("Введите число в допустимом диапазоне");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Неверный формат ввода");
                            }
                        }
                        while (true);
                        logic.DeleteSpaceraft(idtodel);
                        Console.WriteLine(logic.GetAll());
                        Console.WriteLine("Введите любой символ что бы закрыть");
                        Console.ReadKey();
                        Console.Clear();
                        Console.WriteLine(Menu);
                        break;
                    case 4:
                        Console.WriteLine(logic.GetAll());

                        Console.WriteLine("Введите id аппрата для обновления данных:");
                        int idtochangename = 0;         
                        

                        do
                        {
                            string input3 = Console.ReadLine();

                            if (int.TryParse(input3, out idtochangename))
                            {
                                bool exists = logic._repository.ReadAll().Any(s => s.Id == idtochangename);
                                if (exists!)
                                {
                                    break;
                                }
                                else
                                {
                                    Console.WriteLine("Введите число в допустимом диапазоне");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Неверный формат ввода");
                            }
                        }
                        while (true);
                        Console.WriteLine("Введите новое имя:");
                        string tochangename = Console.ReadLine();
                        logic.UpdateName(idtochangename, tochangename);
                        Console.WriteLine("Введите любой символ что бы закрыть");
                        Console.ReadKey();
                        Console.Clear();
                        Console.WriteLine(Menu);
                        break;
                    case 5:
                        Console.WriteLine(logic.GetAll());
                        Console.WriteLine("Введите id аппрата для обновления данных:");
                        int idtochangeDate = 0;
                        
                        do
                        {
                            string input4 = Console.ReadLine();

                            if (int.TryParse(input4, out idtochangeDate))
                            {
                                bool exists = logic._repository.ReadAll().Any(s => s.Id == idtochangeDate);
                                if (exists!)
                                {
                                    break;
                                }
                                else
                                {
                                    Console.WriteLine("Введите число в допустимом диапазоне");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Неверный формат ввода");
                            }
                        }
                        while (true);
                        Console.WriteLine("Введите новую дату запуска:");                        
                        DateOnly newdate;
                        do
                        {
                            string input4 = Console.ReadLine();

                            if (DateOnly.TryParse(input4, out newdate))
                            {
                                //startdate = DateOnly.Parse(input);
                                break;
                            }
                            Console.WriteLine("Неверный формат даты!");

                        }
                        while (true);
                        logic.UpdateDate(idtochangeDate, newdate);
                        Console.WriteLine("Введите любой символ что бы закрыть");
                        Console.ReadKey();
                        Console.Clear();
                        Console.WriteLine(Menu);
                        break;
                    case 6:
                        Console.WriteLine(logic.GetAll());
                        Console.WriteLine("Введите id аппрата для обновления данных:");
                        
                        int idtochangeType = 0;
                        do
                        {
                            string input5 = Console.ReadLine();

                            if (int.TryParse(input5, out idtochangeType))
                            {
                                bool exists = logic._repository.ReadAll().Any(s => s.Id == idtochangeType);
                                if (exists!)
                                {
                                    break;
                                }
                                else
                                {
                                    Console.WriteLine("Введите число в допустимом диапазоне");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Неверный формат ввода");
                            }
                        }
                        while (true);
                        Console.WriteLine("Введите новый тип:");
                        string tochangetype = Console.ReadLine();
                        logic.UpdateType(idtochangeType, tochangetype);
                        Console.WriteLine("Введите любой символ что бы закрыть");
                        Console.ReadKey();
                        Console.Clear();
                        Console.WriteLine(Menu);
                        break;
                    case 7:
                        Console.WriteLine("1.Сортировать по дате (возростание)\n2.Сортировать по дате (убывание)\n3.Сортировать по типу (возрастание)\n4.Сортировать по типу (убывание)");
                        int d = int.Parse(Console.ReadLine());
                        switch(d)
                        {
                            case 1:
                                foreach (Spacecraft s in spacecraftsorterbydate.Sort(true))
                                {
                                    Console.WriteLine(
                                        $"Id: {s.Id}, Название: {s.Name}, Дата запуска: {s.Startyear}, " +
                                        $"тип: {s.Type}, страна: {s.Country}");
                                }; 
                                break;
                            case 2:
                                foreach (Spacecraft s in spacecraftsorterbydate.Sort(false))
                                {
                                    Console.WriteLine(
                                        $"Id: {s.Id}, Название: {s.Name}, Дата запуска: {s.Startyear}, " +
                                        $"тип: {s.Type}, страна: {s.Country}");
                                }
                                ;
                                break;
                            case 3:
                                foreach (Spacecraft s in spacecraftsorterbytype.Sort(true))
                                {
                                    Console.WriteLine(
                                        $"Id: {s.Id}, Название: {s.Name}, Дата запуска: {s.Startyear}, " +
                                        $"тип: {s.Type}, страна: {s.Country}");
                                }
                                ;
                                break;
                            case 4:
                                foreach (Spacecraft s in spacecraftsorterbytype.Sort(false))
                                {
                                    Console.WriteLine(
                                        $"Id: {s.Id}, Название: {s.Name}, Дата запуска: {s.Startyear}, " +
                                        $"тип: {s.Type}, страна: {s.Country}");
                                }
                                ;
                                break;
                        }
                        Console.WriteLine("Введите любой символ что бы закрыть");
                        Console.ReadKey();
                        Console.Clear();
                        Console.WriteLine(Menu);
                        break;
                    case 8:
                        Console.WriteLine("Введите номер страны для фильтрации:");
                        string country2 = "";
                        Console.WriteLine("1. Асашай\n2. СССР\n3. Россия\n4. Китай\n5. Индия\n6. Франция\n7. Япония\n8. Великобритания");
                        do
                        {
                            string input9 = Console.ReadLine();
                            if (int.TryParse(input9, out int c))
                            {
                                if (c >= 1 && c <= 8)
                                {
                                    switch (c)
                                    {
                                        case 1: country2 = "Асашай"; break;
                                        case 2: country2 = "СССР"; break;
                                        case 3: country2 = "Россия"; break;
                                        case 4: country2 = "Китай"; break;
                                        case 5: country2 = "Индия"; break;
                                        case 6: country2 = "Франция"; break;
                                        case 7: country2 = "Япония"; break;
                                        case 8: country2 = "Великобритания"; break;
                                        default: country2 = ""; break;
                                    }
                                    break;
                                }
                                else { Console.WriteLine("Введите число в допустимом диапозоне"); }
                            }
                            else { Console.WriteLine("Невернный формат ввода"); }

                        }
                        while (true);
                        List<Spacecraft> Spacecrafts2 = spacecraftfilter.Filter(country2);
                        string p = "";
                        foreach (Spacecraft spacecraft in Spacecrafts2)
                        {
                            p += "Id космического аппарата:" + spacecraft.Id + ", Назване космического аппарата:" + spacecraft.Name + ", Дата запуска:" + spacecraft.Startyear + ", тип аппарата:" + spacecraft.Type + ", страна производитель:" + spacecraft.Country + " \n";
                        }
                        Console.WriteLine(p);
                        Console.WriteLine("Введите любой символ что бы закрыть");
                        Console.ReadKey();
                        Console.Clear();
                        Console.WriteLine(Menu);
                        break;
                }
            }
        }
    }
}
