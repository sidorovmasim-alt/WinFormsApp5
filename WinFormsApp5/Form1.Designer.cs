namespace WinFormsApp5
{
    partial class Spacecrafts
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panel1 = new Panel();
            label4 = new Label();
            button1 = new Button();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            dateTimePicker1 = new DateTimePicker();
            textBox3 = new TextBox();
            textBox1 = new TextBox();
            panel2 = new Panel();
            button2 = new Button();
            label5 = new Label();
            textBox4 = new TextBox();
            label6 = new Label();
            textBox2 = new TextBox();
            panel3 = new Panel();
            label7 = new Label();
            label8 = new Label();
            button10 = new Button();
            button9 = new Button();
            button8 = new Button();
            panel4 = new Panel();
            button7 = new Button();
            button5 = new Button();
            button6 = new Button();
            button4 = new Button();
            button3 = new Button();
            listBox1 = new ListBox();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaption;
            panel1.Controls.Add(label4);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(dateTimePicker1);
            panel1.Controls.Add(textBox3);
            panel1.Controls.Add(textBox1);
            panel1.Location = new Point(24, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(282, 428);
            panel1.TabIndex = 0;
            // 
            // label4
            // 
            label4.Font = new Font("Roboto", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(16, 18);
            label4.Name = "label4";
            label4.Size = new Size(240, 90);
            label4.TabIndex = 2;
            label4.Text = "Добавление космического аппарата";
            // 
            // button1
            // 
            button1.BackColor = SystemColors.AppWorkspace;
            button1.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button1.Location = new Point(26, 316);
            button1.Name = "button1";
            button1.Size = new Size(212, 86);
            button1.TabIndex = 3;
            button1.Text = "Добавить космический аппарат";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = SystemColors.ControlDarkDark;
            label3.ForeColor = SystemColors.ButtonFace;
            label3.Location = new Point(26, 226);
            label3.Name = "label3";
            label3.Size = new Size(81, 15);
            label3.TabIndex = 2;
            label3.Text = "Тип аппарата";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.BackColor = SystemColors.ControlDarkDark;
            label2.ForeColor = SystemColors.ButtonFace;
            label2.Location = new Point(26, 182);
            label2.Name = "label2";
            label2.Size = new Size(77, 15);
            label2.TabIndex = 2;
            label2.Text = "Дата запуска";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.BackColor = SystemColors.ControlDarkDark;
            label1.ForeColor = SystemColors.ButtonFace;
            label1.Location = new Point(26, 136);
            label1.Name = "label1";
            label1.Size = new Size(166, 15);
            label1.TabIndex = 2;
            label1.Text = "Имя космического аппарата";
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(26, 200);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(200, 23);
            dateTimePicker1.TabIndex = 1;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(26, 246);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(200, 23);
            textBox3.TabIndex = 0;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(26, 154);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(200, 23);
            textBox1.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.ActiveCaption;
            panel2.Controls.Add(button2);
            panel2.Controls.Add(label5);
            panel2.Controls.Add(textBox4);
            panel2.Controls.Add(label6);
            panel2.Location = new Point(324, 12);
            panel2.Name = "panel2";
            panel2.Size = new Size(256, 428);
            panel2.TabIndex = 1;
            // 
            // button2
            // 
            button2.BackColor = SystemColors.ButtonShadow;
            button2.Font = new Font("Roboto", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button2.Location = new Point(26, 250);
            button2.Name = "button2";
            button2.Size = new Size(171, 107);
            button2.TabIndex = 3;
            button2.Text = "Удалить";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // label5
            // 
            label5.Font = new Font("Roboto", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label5.Location = new Point(13, 15);
            label5.Name = "label5";
            label5.Size = new Size(159, 80);
            label5.TabIndex = 0;
            label5.Text = "Удаление космического аппарата";
            // 
            // textBox4
            // 
            textBox4.Location = new Point(6, 162);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(191, 23);
            textBox4.TabIndex = 0;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.BackColor = SystemColors.ControlDarkDark;
            label6.ForeColor = SystemColors.ButtonFace;
            label6.Location = new Point(6, 136);
            label6.Name = "label6";
            label6.Size = new Size(166, 15);
            label6.TabIndex = 2;
            label6.Text = "Имя космического аппарата";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(10, 203);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(159, 23);
            textBox2.TabIndex = 0;
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.ActiveCaption;
            panel3.Controls.Add(label7);
            panel3.Controls.Add(label8);
            panel3.Controls.Add(textBox2);
            panel3.Controls.Add(button10);
            panel3.Controls.Add(button9);
            panel3.Controls.Add(button8);
            panel3.Location = new Point(601, 12);
            panel3.Name = "panel3";
            panel3.Size = new Size(179, 427);
            panel3.TabIndex = 2;
            // 
            // label7
            // 
            label7.Font = new Font("Roboto", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label7.Location = new Point(3, 15);
            label7.Name = "label7";
            label7.Size = new Size(159, 80);
            label7.TabIndex = 0;
            label7.Text = "Обновление данных";
            // 
            // label8
            // 
            label8.BackColor = SystemColors.ControlDarkDark;
            label8.ForeColor = SystemColors.ButtonFace;
            label8.Location = new Point(10, 136);
            label8.Name = "label8";
            label8.Size = new Size(166, 49);
            label8.TabIndex = 2;
            label8.Text = "Введите имя космического аппарата, данне о котором хотите изменить";
            // 
            // button10
            // 
            button10.BackColor = SystemColors.ActiveBorder;
            button10.Font = new Font("Roboto", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button10.Location = new Point(15, 363);
            button10.Name = "button10";
            button10.Size = new Size(147, 49);
            button10.TabIndex = 2;
            button10.Text = "Обновить тип аппарата";
            button10.UseVisualStyleBackColor = false;
            button10.Click += button10_Click;
            // 
            // button9
            // 
            button9.BackColor = SystemColors.ActiveBorder;
            button9.Font = new Font("Roboto", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button9.Location = new Point(15, 308);
            button9.Name = "button9";
            button9.Size = new Size(147, 49);
            button9.TabIndex = 2;
            button9.Text = "Обновить дату запуска";
            button9.UseVisualStyleBackColor = false;
            button9.Click += button9_Click;
            // 
            // button8
            // 
            button8.BackColor = SystemColors.ActiveBorder;
            button8.Font = new Font("Roboto", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button8.Location = new Point(15, 246);
            button8.Name = "button8";
            button8.Size = new Size(147, 49);
            button8.TabIndex = 2;
            button8.Text = "Обновить имя";
            button8.UseVisualStyleBackColor = false;
            button8.Click += button8_Click;
            // 
            // panel4
            // 
            panel4.BackColor = SystemColors.ActiveCaption;
            panel4.Controls.Add(listBox1);
            panel4.Controls.Add(button7);
            panel4.Controls.Add(button5);
            panel4.Controls.Add(button6);
            panel4.Controls.Add(button4);
            panel4.Controls.Add(button3);
            panel4.Location = new Point(790, 12);
            panel4.Name = "panel4";
            panel4.Size = new Size(503, 427);
            panel4.TabIndex = 3;
            // 
            // button7
            // 
            button7.BackColor = SystemColors.ActiveBorder;
            button7.Font = new Font("Roboto", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button7.Location = new Point(293, 361);
            button7.Name = "button7";
            button7.Size = new Size(173, 49);
            button7.TabIndex = 2;
            button7.Text = "Сортировать по типу (убывание)";
            button7.UseVisualStyleBackColor = false;
            button7.Click += button7_Click;
            // 
            // button5
            // 
            button5.BackColor = SystemColors.ActiveBorder;
            button5.Font = new Font("Roboto", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button5.Location = new Point(56, 361);
            button5.Name = "button5";
            button5.Size = new Size(173, 49);
            button5.TabIndex = 2;
            button5.Text = "Сортировать по дате (убывание)";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // button6
            // 
            button6.BackColor = SystemColors.ActiveBorder;
            button6.Font = new Font("Roboto", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button6.Location = new Point(293, 308);
            button6.Name = "button6";
            button6.Size = new Size(173, 49);
            button6.TabIndex = 2;
            button6.Text = "Сортировать по типу (возрастание)";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // button4
            // 
            button4.BackColor = SystemColors.ActiveBorder;
            button4.Font = new Font("Roboto", 11.25F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button4.Location = new Point(56, 308);
            button4.Name = "button4";
            button4.Size = new Size(173, 49);
            button4.TabIndex = 2;
            button4.Text = "Сортировать по дате (возрастание)";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // button3
            // 
            button3.BackColor = SystemColors.ControlDark;
            button3.Font = new Font("Roboto", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 204);
            button3.Location = new Point(13, 263);
            button3.Name = "button3";
            button3.Size = new Size(479, 39);
            button3.TabIndex = 1;
            button3.Text = "Обновить список космических кораблей";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // listBox1
            // 
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 15;
            listBox1.Location = new Point(28, 26);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(445, 214);
            listBox1.TabIndex = 3;
            // 
            // Spacecrafts
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1337, 513);
            Controls.Add(panel4);
            Controls.Add(panel3);
            Controls.Add(panel2);
            Controls.Add(panel1);
            Name = "Spacecrafts";
            Text = "Spacecrafts";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private TextBox textBox3;
        private TextBox textBox1;
        private DateTimePicker dateTimePicker1;
        private Button button1;
        private Label label3;
        private Label label2;
        private Label label1;
        private Panel panel2;
        private Label label4;
        private Label label5;
        private Label label6;
        private TextBox textBox2;
        private Panel panel3;
        private Panel panel4;
        private Button button3;
        private Button button7;
        private Button button5;
        private Button button6;
        private Button button4;
        private Label label7;
        private Label label8;
        private Button button10;
        private Button button9;
        private Button button8;
        private TextBox textBox4;
        private Button button2;
        private ListBox listBox1;
    }
}
