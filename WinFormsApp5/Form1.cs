//using BusinessLogic;
//using ClassLibrary1;
//using DataAccessLayer;
//using DataAccessLayer.Repositories;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.SqlServer;
//using Ninject;
using System.Data;
using System.Security.Authentication.ExtendedProtection;
using System.Xml.Linq;
using Shared;
using IView = Shared.IView;
//using static BusinessLogic.Logic;


namespace WinFormsApp5
{
    /// <summary>
    /// Графическое представление.
    /// Генерирует события при нажатии кнопок и отрисовывает данные.
    /// </summary>
    public partial class Spacecrafts : Form, IView
    {
        //static IKernel ninjectKernel = new StandardKernel(new SimpleConfigModule());
        //Interfacelogic logic = ninjectKernel.Get<Interfacelogic>();
        /// <summary>
        /// Конструктор формы. Инициализирует компоненты интерфейса.
        /// </summary>
        public Spacecrafts(/*Logic logic*/)
        {
            InitializeComponent();
            
        }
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

        public string SpacecraftName => textBox1.Text;
        public DateOnly StartDate => DateOnly.FromDateTime(dateTimePicker1.Value);
        public string SpacecraftType => textBox3.Text;
        public string Country => comboBox1.Text;
        public int DeleteId => int.TryParse(textBox4.Text, out int id) ? id : 0;
        public int UpdateId => int.TryParse(textBox2.Text, out int id) ? id : 0;
        public string FilterCountry => comboBox2.Text;
        private string _newName;
        private string _newType;
        private DateOnly _newDate;
        
        public string NewName => _newName;
        public string NewType => _newType;
        public DateOnly NewDate => _newDate;
        /// <summary>
        /// Отображает список космических аппаратов в ListView.
        /// Принимает коллекцию DTO-объектов, полученных от Презентера.
        /// </summary>
        /// <param name="spacecrafts">Список объектов для отрисовки.</param>

        public void DisplaySpacecrafts(IEnumerable<SpacecraftDto> spacecrafts)
        {
            listView1.Items.Clear();
            foreach (var ship in spacecrafts)
            {
                var item = new ListViewItem(ship.Id.ToString());
                item.SubItems.Add(ship.Name);
                item.SubItems.Add(ship.Type);
                item.SubItems.Add(ship.Country);
                item.SubItems.Add(ship.Startyear.ToString("dd.MM.yyyy"));
                listView1.Items.Add(item);
            }
        }
        /// <summary>
        /// Очищает все текстовые поля ввода. 
        /// </summary>
        public void ClearInputs()
        {
            textBox1.Clear();
            textBox3.Clear();
            textBox2.Clear();
            textBox4.Clear();
            dateTimePicker1.Value = DateTime.Today;
        }
        /// <summary>
        /// Показывает пользователю всплывающее окно с сообщением.
        /// </summary>
        /// <param name="message">Текст сообщения.</param>
        public void ShowMessage(string message)
        {
            MessageBox.Show(message);
        }
        /// <summary>
        /// открывает форму на экране.
        /// </summary>
        public void Run()
        {
            
            Application.Run(this);
        }
        /// <summary>
        /// Активирует событие , которое добавляет довый космический корабль
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button1_Click(object sender, EventArgs e)
        {
            AddSpacecraftClicked?.Invoke();
        }
        /// <summary>
        /// Активирует событие , которое выводит все космические корабли
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button3_Click(object sender, EventArgs e)
        {
            
            ShowAllClicked?.Invoke();

        }
        /// <summary>
        /// Активирует событие , которое меняет назвние корабля
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button8_Click(object sender, EventArgs e)
        {
            
            using (var inputForm = new Formchangename())
            {
                if (inputForm.ShowDialog() == DialogResult.OK)
                {
                    _newName = inputForm.InputValue;
                    UpdateNameClicked?.Invoke();
                }
            }



        }
        /// <summary>
        /// Активирует событие , которое меняет дату старта.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button9_Click(object sender, EventArgs e)
        {
            
            using (var inputForm = new Formchangename())
            {
                if (inputForm.ShowDialog() == DialogResult.OK)
                {
                    if (DateOnly.TryParse(inputForm.InputValue, out DateOnly parsedDate))
                    {
                        _newDate = parsedDate;
                        UpdateDateClicked?.Invoke();
                    }
                    else
                    {
                        MessageBox.Show("Неверный формат даты!");
                    }
                }
            }

        }
        /// <summary>
        /// Активирует событие , которое меняет тип корабля
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button10_Click(object sender, EventArgs e)
        {
            
            using (var inputForm = new Formchangename())
            {
                if (inputForm.ShowDialog() == DialogResult.OK)
                {
                    _newType = inputForm.InputValue;
                    UpdateTypeClicked?.Invoke();
                }
            }


        }
        /// <summary>
        /// Активирует событие , которое сортирует по дате по возрастанию
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button4_Click(object sender, EventArgs e)
        {
            
            SortByDateAscendingClicked?.Invoke();
        }
        /// <summary>
        /// Активирует событие , которое сортирует по дате по убыванию
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button5_Click(object sender, EventArgs e)
        {
            
            SortByDateDesscendingClicked?.Invoke();
        }
        /// <summary>
        /// Активирует событие , которое сортирует по типу на возрастание
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button6_Click(object sender, EventArgs e)
        {
            
            SortByTypeAscendingClicked?.Invoke();
        }
        /// <summary>
        /// Активирует событие , которое сортирует по типу  на убывание
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button7_Click(object sender, EventArgs e)
        {

            
            SortByTypeDesscendingClicked?.Invoke();
        }
        /// <summary>
        /// Активирует событие , которое удаляет космический корабль
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button2_Click(object sender, EventArgs e)
        {
            
            DeleteSpacecraftClicked?.Invoke();

        }
        /// <summary>
        /// Активирует событие , которое фильтрует космические корабли по стране
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button11_Click(object sender, EventArgs e)
        {
            
            FilterClicked?.Invoke();
        }

        //private void button12_Click(object sender, EventArgs e)
        //{
        //    //    string scenario = comboBox3.Text;
        //    //    if (scenario == "Entity")
        //    //    {
        //    //        var efRepo = kernel.Get<IRepository<Spacecraft>>("Entity");
        //    //        logic._repository = efRepo; // Подменяем стратегию в Logic
        //    //    }
        //    //    else
        //    //    {
        //    //        var dapperRepo = _kernel.Get<IRepository<Spacecraft>>("Dapper");
        //    //        logic._repository = dapperRepo;
        //    //    }
        //    //    //logic = new Logic(repo);
        //    //    MessageBox.Show($"Сценарий переключён: {scenario}");
        //}
    }
}
