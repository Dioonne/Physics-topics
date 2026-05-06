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
    public partial class Gravity : Form
    {
        public Gravity()
        {
            InitializeComponent();
        }

        private void numTime_ValueChanged(object sender, EventArgs e)
        {

        }

        private void listBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnGenerate_Click(object sender, EventArgs e)
        {
            listBox1.Items.Clear(); // Очищаем список перед новым расчетом
            double g = 9.8; // Ускорение свободного падения
            int time = (int)numTime.Value; // Берем число из NumericUpDown

            // Цикл for (Критерий №5)
            for (int t = 1; t <= time; t++)
            {
                double velocity = g * t;
                // Добавляем строчку в ListBox
                listBox1.Items.Add($"Second {t}: Velocity = {velocity} m/s");
            }
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            Form1 menu = new Form1();
            menu.Show();
            this.Close();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }
    }
}
