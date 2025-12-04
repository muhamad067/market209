using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace mamadmarket209
{
    public partial class Form1 : Form
    {
        Boolean signed = false;
        public Form1()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            timer1.Enabled = true;
            
        }

        private void timer1_Tick(object sender, EventArgs e)
        {
            String[] pics = { "picture/pic1.jpg","picture/pic2.jpg","picture/pic3.jpg","picture/pic4.jpg"};
            Random rng = new Random();

            int rand1 = rng.Next(0,3);
            pictureBox1.ImageLocation = pics[rand1];
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {

            if (!signed)
            {
                Form2 form = new Form2();
                form.Show();
                signed = true;
            }
            else
            {
                Form3 form_2 = new Form3();
                form_2.Show();
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form4 product = new Form4();
            product.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form8 cart = new Form8();
            cart.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form7 form = new Form7();
            form.Show();
        }

        private void button6_Click(object sender, EventArgs e)
        {
            Form6 form = new Form6();
            form.Show();
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {

        }
    }
}
