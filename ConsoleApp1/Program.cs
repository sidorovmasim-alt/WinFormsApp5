using BusinessLogic;
using ClassLibrary1;
using System.Xml.Linq;

namespace ConsoleApp1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Logic logic = new Logic();
            Console.WriteLine("Меню: \n1.Добавить космический аппарат.\n2.Вывести все космические аппараты\n3.Удалить космический аппарат.\n4.Обновить имя.\n5.Обновить дату старта.\n6.Обновить тип.\n7.Сортировать");
            logic.Spacecrafts.Add(new Spacecraft { name = "Falcon 9", startyear = new DateOnly(2010, 6, 4), type = "Ракета-носитель" });
            logic.Spacecrafts.Add(new Spacecraft { name = "Apollo 11", startyear = new DateOnly(1969, 7, 16), type = "Космический корабль" });
            logic.Spacecrafts.Add(new Spacecraft { name = "Voyager 1", startyear = new DateOnly(1977, 9, 5), type = "Зонд" });
            logic.Spacecrafts.Add(new Spacecraft { name = "Hubble", startyear = new DateOnly(1990, 4, 24), type = "Телескоп" });
            logic.Spacecrafts.Add(new Spacecraft { name = "Curiosity", startyear = new DateOnly(2011, 11, 26), type = "Марсоход" });
            while (true)
            {
                int i =Convert.ToInt32( Console.ReadLine());
                switch (i)
                {
                    case 1:
                    
                            Console.WriteLine("Введите название космического аппарата.");
                            string name = Console.ReadLine();
                            Console.WriteLine("Введите дату запуска космического аппарата.");
                        DateOnly startdate;
                        do
                        {
                            string input = Console.ReadLine();
                            
                            if (DateOnly.TryParse(input, out startdate))
                            {
                                //startdate = DateOnly.Parse(input);
                                break;
                            }
                            Console.WriteLine("Неверный формат даты!");
                            
                        }
                        while(true);
                            Console.WriteLine("Введите тип космического аппарата.");
                            string type = Console.ReadLine();
                            logic.addSpacecraft(name, startdate, type);
                        Console.WriteLine("Космический аппарат добавлен");
                            //Console.WriteLine(logic.Getall());
                        break;
                    case 2:
                    
                            Console.WriteLine(logic.Getall());
                        break;
                    case 3:
                        Console.WriteLine("Введите имя аппрата для удаления");
                        string todel = Console.ReadLine();
                        logic.DeleteCraft(todel);
                        Console.WriteLine(logic.Getall());
                        break;
                    case 4:
                        Console.WriteLine("Введите имя аппрата для обновления данных:");
                        string tochange = Console.ReadLine();
                        Console.WriteLine("Введите новое имя:");
                        string tochangename = Console.ReadLine();
                        logic.Updatename(tochange, tochangename);
                        break;
                    case 5:
                        Console.WriteLine("Введите имя аппрата для обновления данных:");
                        string tochange1 = Console.ReadLine();
                        Console.WriteLine("Введите новую дату запуска:");                        
                        DateOnly newdate;
                        do
                        {
                            string input = Console.ReadLine();

                            if (DateOnly.TryParse(input, out newdate))
                            {
                                //startdate = DateOnly.Parse(input);
                                break;
                            }
                            Console.WriteLine("Неверный формат даты!");

                        }
                        while (true);
                        logic.Updatedate(tochange1, newdate);
                        break;
                    case 6:
                        Console.WriteLine("Введите имя аппрата для обновления данных:");
                        string tochange2 = Console.ReadLine();
                        Console.WriteLine("Введите новый тип:");
                        string tochangetype = Console.ReadLine();
                        logic.Updatetype(tochange2, tochangetype);
                        break;
                    case 7:
                        Console.WriteLine("1.Сортировать по дате (возростание)\n2.Сортировать по дате (убывание)\n3.Сортировать по типу (возрастание)\n4.Сортировать по типу (убывание)");
                        int d = int.Parse(Console.ReadLine());
                        switch(d)
                        {
                            case 1:
                                logic.SortonDate(true); break;
                            case 2:
                                logic.SortonDate(false); break;
                            case 3:
                                logic.Sortontype(true);break;
                            case 4:
                                logic.Sortontype(false);break;
                        }
                        break;
                }
            }
        }
    }
}
