using BusinessLogic;
using System.Xml.Linq;

namespace WinFormsApp5
{
    public partial class Spacecrafts : Form
    {
        Logic logic = new Logic();
        public Spacecrafts()
        {
            InitializeComponent();
        }
        
        private void button1_Click(object sender, EventArgs e)
        {
            string name = textBox1.Text;
            DateOnly startdate = DateOnly.FromDateTime(dateTimePicker1.Value);
            string type = textBox3.Text;
            logic.addSpacecraft(name, startdate, type);
            textBox1.Clear();
            textBox3.Clear();
            dateTimePicker1.Value = DateTime.Today;
        }

        private void button3_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear();
            foreach (var ship in logic.Spacecrafts)
            {
                listBox1.Items.Add($"{ship.name}, {ship.startyear}, {ship.type}");
                listBox1.Items.Add(""); 
            }
            
            //listBox1.Items.Add(logic.Getall());
        }

        private void button8_Click(object sender, EventArgs e)
        {
            string shangename = textBox2.Text;
            using (var inputForm = new Formchangename())
            {
                if (inputForm.ShowDialog() == DialogResult.OK)
                {
                    string value = inputForm.InputValue;
                    logic.Updatename(shangename, value);
                }
            }
            textBox2.Clear();


        }

        private void button9_Click(object sender, EventArgs e)
        {
            string shangename = textBox2.Text;
            DateOnly newdate;
            using (var inputForm = new Formchangename())
            {
                if (inputForm.ShowDialog() == DialogResult.OK)
                {
                    do
                    {
                        string input = inputForm.InputValue;

                        if (DateOnly.TryParse(input, out newdate))
                        {
                            //startdate = DateOnly.Parse(input);
                            break;
                        }
                        Console.WriteLine("Неверный формат даты!");

                    }
                    while (true);
                    logic.Updatedate(shangename, newdate);
                }
            }
            textBox2.Clear();
        }

        private void button10_Click(object sender, EventArgs e)
        {
            string shangename = textBox2.Text;
            using (var inputForm = new Formchangename())
            {
                if (inputForm.ShowDialog() == DialogResult.OK)
                {
                    string value = inputForm.InputValue;
                    logic.Updatetype(shangename, value);
                }
            }
            textBox2.Clear();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            logic.SortonDate(true);
        }

        private void button5_Click(object sender, EventArgs e)
        {
            logic.SortonDate(false);
        }

        private void button6_Click(object sender, EventArgs e)
        {
            logic.Sortontype(true);
        }

        private void button7_Click(object sender, EventArgs e)
        {
            logic.Sortontype(false);
        }

        private void button2_Click(object sender, EventArgs e)
        {
            string todel = textBox4.Text;
            logic.DeleteCraft(todel);
            textBox4.Clear();
        }
    }
}
