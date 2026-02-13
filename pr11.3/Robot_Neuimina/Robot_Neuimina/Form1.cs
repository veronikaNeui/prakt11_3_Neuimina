using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Robot_Neuimina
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

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                robot robot1 = new robot();
                robot robot2 = new robot();
                robot robot3 = new robot();
                List<robot> allRobots = new List<robot>();
                allRobots.Add(robot1);
                allRobots.Add(robot2);
                allRobots.Add(robot3);

                Random rnd = new Random();
                int b = rnd.Next(0, 100);
                robot1.Min(b);
                robot1.kollife = Convert.ToInt32(textBox1.Text);
                label1.Text = "Количество жизней робота1 в начале игры: " + robot1.kollife;
                robot2.kollife = Convert.ToInt32(textBox2.Text);
                label2.Text = "Количество жизней робота2 в начале игры: " + robot2.kollife;
                robot3.kollife = Convert.ToInt32(textBox3.Text);
                label3.Text = "Количество жизней робота3 в начале игры: " + robot3.kollife;
                int a = robot1.kollife;
                robot1.Min(robot1.kollife);
                label4.Text = "Количество жизней робота1 в конце игры: " + Convert.ToString(robot1.Getlife());
                robot2.Min(robot2.kollife);
                label5.Text = "Количество жизней робота1 в конце игры: " + Convert.ToString(robot2.Getlife());
                robot3.Min(robot3.kollife);
                label6.Text = "Количество жизней робота1 в конце игры: " + Convert.ToString(robot3.Getlife());
            }
            catch
            {
                MessageBox.Show("Некорректный ввод");
            }
        }
    }
}
