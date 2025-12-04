using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SQLite;

namespace mamadmarket209
{
    public partial class Form2 : Form
    {
        public Form2()
        {
            InitializeComponent();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Boolean flag = false;
            if (textBox1.Text == "")
            {
                flag = true;
                label6.Text = "The name is empty";
            }
            if (textBox2.Text == "")
            {
                flag = true;
                label7.Text = "Username is empty";
            }
            if (textBox3.Text == "")
            {
                flag = true;
                label8.Text = "The age is empty";
            }
            if (textBox4.Text == "")
            {
                flag = true;
                label9.Text = "The password is empty";
            }
          


            if (!flag)
            {
                User usr = new User();
                usr.processor(textBox1.Text, textBox2.Text, textBox3.Text, textBox4.Text);
                usr.save_process();
                MessageBox.Show("The registration process has been completed ! \n welcome " + textBox1.Text);
                this.Close();
            } 
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }
    }
}
