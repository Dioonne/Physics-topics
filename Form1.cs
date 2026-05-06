using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Xml.Linq;

namespace Addina_vs
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox1.Text))
            {
                MessageBox.Show("Error: Please write your name!");
            }
            else if (comboBox1.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a Physics topic from the list!");
            }
            else if (!checkBox1.Checked)
            {
                MessageBox.Show("Please check the 'I am ready' box!");
            }
            else
            {
                string user = textBox1.Text;
                string topic = comboBox1.SelectedItem.ToString();


                // Добавляем '$', чтобы {user} и {topic} превратились в реальные слова
                label1.Text = $"Hello {user}! Let's study {topic}.";

                // 3. Логика выбора темы и открытия форм
                if (topic == "Dynamics")
                {
                    Dynamics formDyn = new Dynamics();
                    formDyn.Show();
                    this.Hide();
                }
                else if (topic == "Mechanics")
                {
                    Mechanics formMech = new Mechanics();
                    formMech.Show();
                    this.Hide();
                }
                else if (topic == "Gravity")
                {
                    Gravity formGrav = new Gravity();
                    formGrav.Show();
                    this.Hide();
                }
            }
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {

        }
    }
}
