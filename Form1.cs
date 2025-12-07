using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace WindowsFormsApplication21
{
    public partial class Form1 : Form
    {
        string login = "admin";
        string password = "1234";

        public Form1()
        {
            InitializeComponent();
        }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            string log = textBox1.Text;
            string pas = textBox2.Text;

            if (string.IsNullOrEmpty(log) || string.IsNullOrEmpty(pas) )
            {
                MessageBox.Show("Введите логин и пароль!");
                return;
            }
            if (log == login && pas == password)
            {
                Form2 newForm = new Form2();
                newForm.Show();
                this.Hide();
            }
            else
            {
                MessageBox.Show("Не правильно введен логин или пароль!", "Внимание!");
            }
        }
        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
