using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Addina_vs
{
    public partial class Dynamics : Form
    {
        public Dynamics()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                // Берем текст из TextBox и превращаем в числа (double - для дробей)
                double mass = double.Parse(txtMass.Text);
                double acceleration = double.Parse(txtAccel.Text);

                // Формула
                double force = mass * acceleration;

                // Вывод результата
                lblResult.Text = $"Result: Force = {force} N";
            }
            catch
            {
                // Защита от ошибок, если ввели буквы вместо цифр
                MessageBox.Show("Please enter valid numbers!");
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form1 menu = new Form1();
            menu.Show();
            this.Close(); // Закрываем текущую форму
        }

        private void lblResult_Click(object sender, EventArgs e)
        {

        }

        private void Dynamics_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
