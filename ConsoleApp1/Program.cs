//using BusinessLogic;
//using ClassLibrary1;
//using DataAccessLayer;
//using DataAccessLayer.Repositories;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
//using Ninject;
using System.Data;
using System.Xml.Linq;
using Shared;
//using static BusinessLogic.Logic;

namespace ConsoleApp1
{
    /// <summary>
    /// Консольное представление
    /// Отвечает за отображение данных в консоль и генерацию событий 
    /// </summary>
    public class Program: IConsoleView
    {
        //Spacecraftsorter spacecraftsorter1;
        //Spacecraftfilter spacecraftfilter;
        ////private const string ConnectionString =

        ////    "Data Source=(LocalDB)\\MSSQLLocalDB;AttachDbFilename=C:\\Users\\tanya\\source\\repos\\WinFormsApp5\\DataAccessLayer\\DataAccessLayer.mdf;Integrated Security=True";
        //static IKernel ninjectKernel = new StandardKernel(new SimpleConfigModule());
        //static Logic logic = ninjectKernel.Get<Logic>();

        private string _name;
        private DateOnly _startDate;
        private string _type;
        private string _country;

        private int _deleteId;
        private int _updateId;
        private string _newName;
        private string _newType;
        private DateOnly _newDate;
        private string _filterCountry;
        private int _sortChoice;

        public string SpacecraftName => _name;
        public DateOnly StartDate => _startDate;
        public string SpacecraftType => _type;
        public string Country => _country;
        public int DeleteId => _deleteId;
        public int UpdateId => _updateId;
        public string NewName => _newName;
        public string NewType => _newType;
        public DateOnly NewDate => _newDate;
        public string FilterCountry => _filterCountry;
        public int SortChoice => _sortChoice;

        /// <summary>
        /// событие на нажатие кнопки добновления космического аппарата
        /// </summary>
        public event Action AddSpacecraftClicked;
        /// <summary>
        /// Событие на нажатие кнопки удаление космического аппарата
        /// </summary>
        public event Action DeleteSpacecraftClicked;
        /// <summary>
        ///  событие на нажатие кнопки обновления имени.
        /// </summary>
        public event Action UpdateNameClicked;
        /// <summary>
        /// Событие на нажатие кнопки обновления типа
        /// </summary>
        public event Action UpdateTypeClicked;
        /// <summary>
        /// событие на нажатие кнопки обновления даты.
        /// </summary>
        public event Action UpdateDateClicked;
        /// <summary>
        /// Событие на нажатие кнопки сортировки по дате в возростающем порядке
        /// </summary>
        public event Action SortByDateAscendingClicked;
        /// <summary>
        /// Событие на нажатие кнопки в убывающем порядке
        /// </summary>
        public event Action SortByDateDesscendingClicked;
        /// <summary>
        /// Событие на нажатие кнопки сортирвки по типу в возростающем порядке
        /// </summary>
        public event Action SortByTypeAscendingClicked;
        /// <summary>
        /// Событие на нажатие кнопки сортировки по типу в убывающем порядке.
        /// </summary>
        public event Action SortByTypeDesscendingClicked;
        /// <summary>
        /// Событие на нажатие кнопки фильтрации по стране производителю.
        /// </summary>
        public event Action FilterClicked;
        /// <summary>
        /// Событие на нажатие кнопки показать все объекты
        /// </summary>
        public event Action ShowAllClicked;
        /// <summary>
        /// Выводит список космических аппаратов в консоль.
        /// </summary>
        /// <param name="spacecrafts">Коллекция DTO-объектов для отображения.</param>
        public void DisplaySpacecrafts(IEnumerable<SpacecraftDto> spacecrafts)
        {
            Console.Clear();
            Console.WriteLine("Список космических аппаратов:");
            if (!spacecrafts.Any())
            {
                Console.WriteLine("Список пуст.");
                return;
            }
            foreach (var ship in spacecrafts)
            {
                Console.WriteLine($"Id: {ship.Id} | Имя: {ship.Name} | Дата: {ship.Startyear:dd.MM.yyyy} | Тип: {ship.Type} | Страна: {ship.Country}");
            }
        }
        /// <summary>
        /// Очищает поля ввода (сохраненные во внутренних переменных View).
        /// Вызывается Презентером после успешной операции добавления или обновления.
        /// </summary>
        public void ClearInputs()
        {
            _name = null;
            _type = null;
            _country = null;
            _newName = null;
            _newType = null;
            //_startDate = null;
        }
        /// <summary>
        /// Выводит сообщение об ошибке или успехе.
        /// Метод вызывается Презентером.
        /// </summary>
        /// <param name="message">Текст сообщения.</param>
        public void ShowMessage(string message)
        {
            Console.WriteLine($">> {message}");
        }
        /// <summary>
        /// Точка входа для запуска View (реализация метода из интерфейса IView).
        /// Делегирует управление основному циклу меню.
        /// </summary>
        public void Run()
        {
            // Для консоли это наш бесконечный цикл меню
            RunMenu();
        }
        /// <summary>
        /// Точка входа в приложение.
        /// </summary>
        static void Main(string[] args)
        {
            //var consoleView = new Program();
            //consoleView.RunMenu();
        }
        /// <summary>
        /// Отображает меню, считывает ввод пользователя, заполняет свойства View 
        /// и генерирует события для Презентера.
        /// </summary>
        public void RunMenu()
        {

            string Menu = "Меню (введите номер действия): \n1.Добавить космический аппарат.\n2.Вывести все космические аппараты\n3.Удалить космический аппарат.\n4.Обновить имя.\n5.Обновить дату старта.\n6.Обновить тип.\n7.Сортировать\n8. Фильтровать по стране.";
            Console.WriteLine(Menu);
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
                            _name = Console.ReadLine();
                        Console.WriteLine("Введите дату запуска космического аппарата.");
                        
                        
                            do
                            {
                                
                                string input1 = Console.ReadLine();

                                if (DateOnly.TryParse(input1, out _startDate))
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
                            _type = Console.ReadLine();
                        Console.WriteLine("Выберите из списка страну производителя");
                        Console.WriteLine("1. Асашай\n2. СССР\n3. Россия\n4. Китай\n5. Индия\n6. Франция\n7. Япония\n8. Великобритания");
                        do
                        {
                            string inputCountry = Console.ReadLine();
                            if (int.TryParse(inputCountry, out int c) && c >= 1 && c <= 8)
                            {
                                
                                _country = c switch
                                {
                                    1 => "Асашай",
                                    2 => "СССР",
                                    3 => "Россия",
                                    4 => "Китай",
                                    5 => "Индия",
                                    6 => "Франция",
                                    7 => "Япония",
                                    8 => "Великобритания",
                                    _ => ""
                                };
                                break;
                            }
                            else
                            {
                                Console.WriteLine("Введите число от 1 до 8.");
                            }
                        } while (true);

                        
                        AddSpacecraftClicked?.Invoke();

                        
                        Console.WriteLine("\nКосмический аппарат добавлен. Нажмите любую клавишу");
                        Console.ReadKey();
                        Console.Clear();
                        Console.WriteLine(Menu);
                        break;
                    case 2:

                        ShowAllClicked?.Invoke();
                        Console.WriteLine("Введите любой символ что бы закрыть");
                        Console.ReadKey();
                        Console.Clear();
                        Console.WriteLine(Menu);
                        break;
                    case 3:
                        ShowAllClicked?.Invoke();
                        Console.WriteLine("Введите Id аппрата для удаления");




                        if (int.TryParse(Console.ReadLine(), out _deleteId))
                        {
                            
                            DeleteSpacecraftClicked?.Invoke();
                        }
                        else
                        {
                            ShowMessage("Неверный формат ввода. Ожидалось число.");
                        }
                        //ShowAllClicked?.Invoke();
                        Console.WriteLine("Введите любой символ что бы закрыть");
                        Console.ReadKey();
                        Console.Clear();
                        Console.WriteLine(Menu);
                        break;
                    
                    case 4:
                        ShowAllClicked?.Invoke();
                        
                        Console.WriteLine("Введите Id аппарата для обновления имени:");

                        
                        if (int.TryParse(Console.ReadLine(), out _updateId))
                        {
                            
                            Console.WriteLine("Введите новое имя:");
                            _newName = Console.ReadLine();

                          
                            UpdateNameClicked?.Invoke();
                        }
                        else
                        {
                            Console.WriteLine("Неверный формат ввода ID. Ожидалось число.");
                        }

                        Console.WriteLine("\nНажмите любую клавишу для продолжения");
                        Console.ReadKey();
                        Console.Clear();
                        Console.WriteLine(Menu);
                        break;
                    case 5:
                        ShowAllClicked?.Invoke();
                        Console.WriteLine("Введите id аппрата для обновления данных:");
                        

                        if (int.TryParse(Console.ReadLine(), out _updateId))
                        {
                            
                            Console.WriteLine("Введите новую дату запуска");
                            do
                            {
                                string inputDate = Console.ReadLine();
                                
                                if (DateOnly.TryParse(inputDate, out _newDate))
                                {
                                    break;
                                }
                                Console.WriteLine("Неверный формат даты! Введите ещё раз (гггг-мм-дд):");
                            } while (true);

                            
                            UpdateDateClicked?.Invoke();
                        }
                        else
                        {
                            Console.WriteLine("Неверный формат ввода ID. Ожидалось число.");
                        }

                        Console.WriteLine("\nНажмите любую клавишу для продолжения");
                        Console.ReadKey();
                        Console.Clear();
                        Console.WriteLine(Menu);
                        break;
                    case 6:
                        ShowAllClicked?.Invoke();
                        Console.WriteLine("Введите id аппрата для обновления данных:");


                        if (int.TryParse(Console.ReadLine(), out _updateId))
                        {
                            
                            Console.WriteLine("Введите новый тип:");
                            _newType = Console.ReadLine();

                            
                            UpdateTypeClicked?.Invoke();
                        }
                        else
                        {
                            Console.WriteLine("Неверный формат ввода ID. Ожидалось число.");
                        }

                        Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                        Console.ReadKey();
                        Console.Clear();
                        Console.WriteLine(Menu);
                        break;
                    case 7:
                        Console.WriteLine("1.Сортировать по дате (возростание)\n2.Сортировать по дате (убывание)\n3.Сортировать по типу (возрастание)\n4.Сортировать по типу (убывание)");
                        if (int.TryParse(Console.ReadLine(), out int sortChoice))
                        {
                            
                            switch (sortChoice)
                            {
                                case 1:
                                    SortByDateAscendingClicked?.Invoke();
                                    break;
                                case 2:
                                    SortByDateDesscendingClicked?.Invoke();
                                    break;
                                case 3:
                                    SortByTypeAscendingClicked?.Invoke();
                                    break;
                                case 4:
                                    SortByTypeDesscendingClicked?.Invoke();
                                    break;
                                
                                default:
                                    Console.WriteLine("Неверный пункт меню.");
                                    break;
                            }
                        }
                        else
                        {
                            Console.WriteLine("Неверный формат ввода.");
                        }

                        Console.WriteLine("\nНажмите любую клавишу для продолжения");
                        Console.ReadKey();
                        Console.Clear();
                        Console.WriteLine(Menu);
                        break;
                    case 8:
                        Console.WriteLine("Введите номер страны для фильтрации:");
                        
                        Console.WriteLine("1. Асашай\n2. СССР\n3. Россия\n4. Китай\n5. Индия\n6. Франция\n7. Япония\n8. Великобритания");
                        do
                        {
                            string inputCountry = Console.ReadLine();
                            if (int.TryParse(inputCountry, out int c) && c >= 1 && c <= 8)
                            {
                                
                                _filterCountry = c switch
                                {
                                    1 => "Асашай",
                                    2 => "СССР",
                                    3 => "Россия",
                                    4 => "Китай",
                                    5 => "Индия",
                                    6 => "Франция",
                                    7 => "Япония",
                                    8 => "Великобритания",
                                    _ => ""
                                };
                                break;
                            }
                            else
                            {
                                Console.WriteLine("Введите число от 1 до 8.");
                            }
                        } while (true);

                      
                        FilterClicked?.Invoke();

                        Console.WriteLine("\nНажмите любую клавишу для продолжения...");
                        Console.ReadKey();
                        Console.Clear();
                        Console.WriteLine(Menu);
                        break;
                }
            }
        }
    }
}
