using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.OleDb;

namespace WindowsFormsApplication21
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void btnContinue_Click(object sender, EventArgs e)
        {
            try
            {
             
                string name, phone, address, flowers, deliveryDate;
                name = textBox1.Text;
                phone = textBox2.Text;
                address = textBox3.Text;
                flowers = comboBox1.Text;
                deliveryDate = dateTimePicker1.Value.ToShortDateString();

                
                string connectionString = "Provider=Microsoft.ACE.OLEDB.12.0;Data Source=FlowersDatabase.accdb";
                OleDbConnection dbConnection = new OleDbConnection(connectionString);

                dbConnection.Open();

                
                string query = "INSERT INTO Orders (Name, Phone, Address, Flowers, DeliveryDate, OrderDate) " +
                               "VALUES ('" + name + "', '" + phone + "', '" + address + "', '" + flowers + "', '" + deliveryDate + "', '" + DateTime.Now.ToShortDateString() + "')";

                OleDbCommand dbCommand = new OleDbCommand(query, dbConnection);

                if (dbCommand.ExecuteNonQuery() != 1)
                    MessageBox.Show("Ошибка выполнения запроса", "Внимание!");
                else
                    MessageBox.Show("Данные добавлены", "Внимание!");

                dbConnection.Close();

                
                string orderInfo = "Имя: " + name + "\r\n" +
                                   "Телефон: " + phone + "\r\n" +
                                   "Адрес: " + address + "\r\n" +
                                   "Цветы: " + flowers + "\r\n" +
                                   "Дата доставки: " + deliveryDate;

                Form3 form3 = new Form3(orderInfo);
                form3.Show();
                this.Hide();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка");
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
         
        }

        private void Form2_Load(object sender, EventArgs e)
        {
         
            comboBox1.Items.AddRange(new string[] {
                "Розы", "Тюльпаны", "Хризантемы", "Герберы", "Орхидеи", "Лилии"
            });
        }
    }
}