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
using System.Collections;

namespace mamadmarket209
{
    public partial class Form4 : Form
    {
        public Form4()
        {
            InitializeComponent();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            string connectionString = "Data Source=mmdmarket.db;Version=3;";
            SQLiteConnection connection = new SQLiteConnection(connectionString);
            var ids = new ArrayList();

            string querys = "SELECT ID FROM Product ";
            SQLiteCommand queryCommands = new SQLiteCommand(querys, connection);

            connection.Open();
            SQLiteDataReader reader = queryCommands.ExecuteReader();
            while (reader.Read())
            {
                ids.Add(reader["ID"]);
            }
            connection.Close();
            int count = 1;
            foreach (var i in ids)
            {
                SQLiteConnection new_connection = new SQLiteConnection(connectionString);
                new_connection.Open();

                string query = "SELECT PIC,NAME FROM Product WHERE ID = " + i;
                SQLiteCommand queryCommand = new SQLiteCommand(query, new_connection);


                SQLiteDataReader reader_1 = queryCommand.ExecuteReader();
                var pic = new ArrayList();
                var name = new ArrayList();
                while (reader_1.Read())
                {
                    pic.Add((string)reader_1["pic"]);
                    name.Add((string)reader_1["name"]);
                }

                string pic_path = "";
                string rname = "";

                foreach (string inc in pic)
                {
                    pic_path = inc;
                }
                foreach (string inct in name)
                {
                    rname = inct;
                }

                switch (count)
                {
                    case 1:
                        pictureBox1.ImageLocation = pic_path;
                        label1.Visible = true;
                        button1.Visible = true;
                        label1.Text = rname;
                        break;
                    case 2:
                        pictureBox2.ImageLocation = pic_path;
                        label2.Visible = true;
                        button2.Visible = true;
                        label2.Text = rname;
                        break;
                    case 3:
                        pictureBox3.ImageLocation = pic_path;
                        label3.Visible = true;
                        button3.Visible = true;
                        label3.Text = rname;
                        break;
                    case 4:
                        pictureBox4.ImageLocation = pic_path;
                        label4.Visible = true;
                        button4.Visible = true;
                        label4.Text = rname;
                        break;

                }
                count += 1;
                new_connection.Close();
            }
        }

        private void button6_Click(object sender, EventArgs e)
        {
            dialog dlg = new dialog();
            dlg.new_dialog(1);
            Form5 details = new Form5();
            details.Show();
            this.Close(); 
        }

        private void button7_Click(object sender, EventArgs e)
        {
            dialog dlg = new dialog();
            dlg.new_dialog(2);
            Form5 details = new Form5();
            details.Show();
        }

        private void button8_Click(object sender, EventArgs e)
        {
            dialog dlg = new dialog();
            dlg.new_dialog(3);
            Form5 details = new Form5();
            details.Show();
        }

        private void button9_Click(object sender, EventArgs e)
        {
            dialog dlg = new dialog();
            dlg.new_dialog(4);
            Form5 details = new Form5();
            details.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form4 product = new Form4();
            product.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form2 form = new Form2();
            form.Show();
        }

        private void button11_Click(object sender, EventArgs e)
        {
            Form6 profile = new Form6();
            profile.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Form8 cart = new Form8();
            cart.Show();
        }
    }
}
