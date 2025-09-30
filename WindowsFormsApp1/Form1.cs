using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using System.Data.SqlClient;
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using WindowsFormsApp1;
using System.Text.RegularExpressions;

namespace WindowsFormsApp1
{
    public partial class Form1 : Form
    {
       
        private Timer timer1;
        private string connectionString = "Server=DESKTOP-GA8U1F2\\SQLEXPRESS;Database=надяпрак;Trusted_Connection=True;";

        public Form1()
        {
            InitializeComponent();
            
            toolTip1.SetToolTip(textBox1, "Введите здесь текст");
            timer1 = new Timer();
            timer1.Tick += Timer_Tick; // Подписка на событие Tick
            timer1.Start();
        }

        private void Timer_Tick(object sender, EventArgs e)
        {
            // Обновляем текст метки с текущим временем
            label9.Text = DateTime.Now.ToString("HH:mm:ss");
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox1.Checked)
            {
                checkBox2.Checked = false;
            }
        }

        private void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (checkBox2.Checked)
            {
                checkBox1.Checked = false;
            }
        }

        private void button1_Click_1(object sender, EventArgs e)
        {
            using (SqlConnection connection = new SqlConnection(connectionString))
            {
                connection.Open();
                string query = "INSERT INTO reg (имя, фамилия, отчество, возраст, город, телефон, дата_рождения, оценка) VALUES (@имя, @фамилия, @отчество,@возраст, @город, @телефон, @дата_рождения,  @оценка)";
                using (SqlCommand command = new SqlCommand(query, connection))
                {
                    command.Parameters.AddWithValue("@имя", textBox1.Text);
                    command.Parameters.AddWithValue("@фамилия", textBox2.Text);
                    command.Parameters.AddWithValue("@отчество", textBox3.Text);

                    command.Parameters.AddWithValue("@возраст", checkBox1.ToString());
                    command.Parameters.AddWithValue("@город", comboBox1.SelectedItem.ToString());
                    command.Parameters.AddWithValue("@телефон", maskedTextBox1.Text);
                    command.Parameters.AddWithValue("@дата_рождения", monthCalendar1.SelectionStart);

                    command.Parameters.AddWithValue("@оценка", checkBox3.ToString());
                    //command.Parameters.AddWithValue("@id_пользователя", 1);

                    int result = command.ExecuteNonQuery();

                    if (result > 0)
                    {
                        MessageBox.Show("Data saved successfully!");
                    }
                    else
                    {
                        MessageBox.Show("Error saving data.");
                    }
                }
            }
            Form2 form2 = new Form2();
            form2.Show();
        }

       

        private void textBox1_Validating(object sender, CancelEventArgs e)
        {
            if (!Regex.IsMatch(textBox1.Text, @"^[a-zA-Zа-яА-ЯёЁ]+$"))
            {
                // Устанавливаем сообщение об ошибке
                errorProvider1.SetError(textBox1, "Введите только буквы.");
                e.Cancel = true; // Отменяем событие, чтобы фокус остался на TextBox
            }
            else
            {
                // Убираем сообщение об ошибке
                errorProvider1.SetError(textBox1, string.Empty);
            }
        }
    }
}