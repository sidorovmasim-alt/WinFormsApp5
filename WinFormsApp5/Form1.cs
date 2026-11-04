using BusinessLogic;
using ClassLibrary1;
using DataAccessLayer;
using DataAccessLayer.Repositories;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.SqlServer;
using Ninject;
using System.Data;
using System.Security.Authentication.ExtendedProtection;
using System.Xml.Linq;
using static BusinessLogic.Logic;


namespace WinFormsApp5
{
    public partial class Spacecrafts : Form
    {
        static IKernel ninjectKernel = new StandardKernel(new SimpleConfigModule());

        Logic logic = ninjectKernel.Get<Logic>();
        Interfacesorter spacecraftsorterbytype = ninjectKernel.Get<Interfacesorter>("ByType");
        Interfacesorter spacecraftsorterbydate = ninjectKernel.Get<Interfacesorter>("ByDate");
        Interfacefilter spacecraftfilter = ninjectKernel.Get<Interfacefilter>("ByContry");
        public Spacecrafts(/*Logic logic*/)
        {
            InitializeComponent();
            
        }
        /// <summary>
        /// Добавляет довый космический корабль
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button1_Click(object sender, EventArgs e)
        {
            string name = textBox1.Text;
            DateOnly startdate = DateOnly.FromDateTime(dateTimePicker1.Value);
            string type = textBox3.Text;
            string country = comboBox1.Text;
            logic.AddSpacecraft(name, startdate, type, country);
            textBox1.Clear();
            textBox3.Clear();

            dateTimePicker1.Value = DateTime.Today;
        }
        /// <summary>
        /// Выводит все космические корабли
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button3_Click(object sender, EventArgs e)
        {
            listView1.Items.Clear();
            foreach (var ship in logic._repository.ReadAll())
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
        /// Меняет назвние корабля
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button8_Click(object sender, EventArgs e)
        {
            int idtochangename = 0;
            bool isValid = false;


            string input3 = textBox2.Text;

            if (int.TryParse(input3, out idtochangename))
            {
                if (logic._repository.ReadAll().Any(s => s.Id == idtochangename))
                {
                    isValid = true;
                    using (var inputForm = new Formchangename())
                    {
                        if (inputForm.ShowDialog() == DialogResult.OK)
                        {
                            string value = inputForm.InputValue;
                            logic.UpdateName(idtochangename, value);
                        }
                    }
                    textBox2.Clear();
                }
                else
                {
                    MessageBox.Show("Неверный диапозон");
                    textBox2.Clear();
                }
            }
            else
            {
                MessageBox.Show("Неверный формат ввода");
                textBox2.Clear();
            }




        }
        /// <summary>
        /// Меняет дату
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button9_Click(object sender, EventArgs e)
        {
            int idtochangedate = 0;
            bool isValid = false;

            string input3 = textBox2.Text;

            if (int.TryParse(input3, out idtochangedate))
            {
                if (logic._repository.ReadAll().Any(s => s.Id == idtochangedate))
                {
                    isValid = true;
                    DateOnly newdate;
                    using (var inputForm = new Formchangename())
                    {
                        if (inputForm.ShowDialog() == DialogResult.OK)
                        {

                            string input = inputForm.InputValue;

                            if (DateOnly.TryParse(input, out newdate))
                            {
                                //startdate = DateOnly.Parse(input);

                            }
                            else
                            {
                                MessageBox.Show("Неверный формат даты!\n Введите дату ещё раз.");
                            }
                            logic.UpdateDate(idtochangedate, newdate);
                        }
                    }
                    textBox2.Clear();
                }
                else
                {
                    MessageBox.Show("Неверный диапозон");
                    textBox2.Clear();
                }
            }
            else
            {
                MessageBox.Show("Неверный формат ввода");
                textBox2.Clear();
            }


        }
        /// <summary>
        /// Меняет тип корабля
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button10_Click(object sender, EventArgs e)
        {
            int idtochangetype = 0;
            bool isValid = false;


            string input3 = textBox2.Text;

            if (int.TryParse(input3, out idtochangetype))
            {
                if (logic._repository.ReadAll().Any(s => s.Id == idtochangetype))
                {
                    isValid = true;
                    using (var inputForm = new Formchangename())
                    {
                        if (inputForm.ShowDialog() == DialogResult.OK)
                        {
                            string value = inputForm.InputValue;
                            logic.UpdateType(idtochangetype, value);
                        }
                    }
                    textBox2.Clear();
                }
                else
                {
                    MessageBox.Show("Неверный диапозон");
                    textBox2.Clear();
                }
            }
            else
            {
                MessageBox.Show("Неверный формат ввода");
                textBox2.Clear();
            }


        }
        /// <summary>
        /// сортирует по дате по возрастанию
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button4_Click(object sender, EventArgs e)
        {
            listView1.Items.Clear();
            foreach (var ship in spacecraftsorterbydate.Sort(true))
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
        /// Сортирует по дате по убыванию
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button5_Click(object sender, EventArgs e)
        {
            listView1.Items.Clear();
            foreach (var ship in spacecraftsorterbydate.Sort(false))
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
        /// Сортировка по типу возрастание
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button6_Click(object sender, EventArgs e)
        {
            listView1.Items.Clear();
            foreach (var ship in spacecraftsorterbytype.Sort(true))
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
        /// Сортировка по типу убывание
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button7_Click(object sender, EventArgs e)
        {
            
            listView1.Items.Clear();
            foreach (var ship in spacecraftsorterbytype.Sort(false))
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
        /// Удаляет космический корабль
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button2_Click(object sender, EventArgs e)
        {
            int idtodel = 0;
            bool isValid = false;


            string input2 = textBox4.Text;

            if (int.TryParse(input2, out idtodel))
            {
                if (logic._repository.ReadAll().Any(s => s.Id == idtodel))
                {
                    isValid = true;
                    logic.DeleteSpaceraft(idtodel);
                    textBox4.Clear();
                }
                else
                {
                    MessageBox.Show("Неверный диапозон");

                }
            }
            else
            {
                MessageBox.Show("Неверный формат ввода");
            }


        }
        /// <summary>
        /// фильтрует космические корабли по стране
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button11_Click(object sender, EventArgs e)
        {
            string country2 = comboBox2.Text;
            List<Spacecraft> Spacecrafts2 = spacecraftfilter.Filter(country2);
            listView1.Items.Clear();
            foreach (var ship in Spacecrafts2)
            {
                var item = new ListViewItem(ship.Id.ToString());
                item.SubItems.Add(ship.Name);
                item.SubItems.Add(ship.Type);
                item.SubItems.Add(ship.Country);
                item.SubItems.Add(ship.Startyear.ToString("dd.MM.yyyy"));
                listView1.Items.Add(item);
            }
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
