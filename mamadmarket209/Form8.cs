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
    public partial class Form8 : Form
    {
        public Form8()
        {
            InitializeComponent();
        }
        int rrprice = 500000;
        int amount = 2;

        private void Form8_Load(object sender, EventArgs e)
        {

            string newconnectionString = "Data Source=C:/Users/ASUS/Downloads/drive-download-20250102T204400Z-001/WindowsFormsApplication1/WindowsFormsApplication1/project.db;Version=3;";
            SQLiteConnection new_connection = new SQLiteConnection(newconnectionString);
            new_connection.Open();
            string query = "SELECT PRODUCTID FROM CART WHERE USERID = " + 1;
            SQLiteCommand queryCommand = new SQLiteCommand(query, new_connection);

            SQLiteDataReader reader_1 = queryCommand.ExecuteReader();
            var ids = new ArrayList();
            while (reader_1.Read())
            {
                ids.Add(reader_1["productid"]);
            }


            new_connection.Close();

            int counter = 1;
            foreach (var i in ids)
            {
                string connectionString = "Data Source=mmdmarket.db;Version=3;";
                SQLiteConnection connection = new SQLiteConnection(connectionString);
                connection.Open();
                string querys = "SELECT * FROM Product WHERE ID = " + i;
                SQLiteCommand querysCommand = new SQLiteCommand(querys, connection);

                SQLiteDataReader reader = querysCommand.ExecuteReader();

                var name = new ArrayList();
                var size = new ArrayList();
                var color = new ArrayList();
                var price = new ArrayList();

                while (reader.Read())
                {
                    name.Add((string)reader["name"]);
                    size.Add((string)reader["size"]);
                    color.Add((string)reader["color"]);
                    price.Add((string)reader["price"]);
                }
                string rname = "";
                string rsize = "";
                string rcolor = "";
                string rprice = "";



                foreach (string ii in name)
                {
                    rname = ii;
                }
                foreach (string inc in size)
                {
                    rsize = inc;
                }
                foreach (string inct in color)
                {
                    rcolor = inct;
                }
                foreach (string inctan in price)
                {
                    rprice = inctan;
                }


                switch (counter)
                {
                    case 1:
                        richTextBox1.Text = "product name : " + rname;
                        richTextBox2.Text = "product size : " + rsize;
                        richTextBox3.Text = "product color : " + rcolor;
                        richTextBox4.Text = "product amount : " + amount;
                        richTextBox5.Text = "product amount : " + (rrprice * amount).ToString();
                        button4.Visible = true;
                        button5.Visible = true;
                        break;
                    case 2:
                        richTextBox6.Text = "product name : " + rname;
                        richTextBox7.Text = "product size : " + rsize;
                        richTextBox8.Text = "product color : " + rcolor;
                        richTextBox9.Text = "product amount : " + amount;
                        richTextBox10.Text = "product amount : " + (rrprice * amount).ToString();
                        button2.Visible = true;
                        button3.Visible = true;
                        break;
                   
                }


                counter++;
            }
            counter = counter - 1;
            richTextBox11.Text = "you have " + counter + " unpaid invoices !";

        }

        private void richTextBox9_TextChanged(object sender, EventArgs e)
        {

        }

        private void button5_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=mmdmarket.db;Version=3;";
            SQLiteConnection connection = new SQLiteConnection(connectionString);
            connection.Open();
            string querys = "DELETE FROM CART WHERE CARTID = " + 1;
            SQLiteCommand querysCommand = new SQLiteCommand(querys, connection);

            SQLiteDataReader reader = querysCommand.ExecuteReader();
            this.Refresh();
            Refresh();
            this.Hide();
            Form8 ss = new Form8();
            ss.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=mmdmarket.db;Version=3;";
            SQLiteConnection connection = new SQLiteConnection(connectionString);
            connection.Open();
            string querys = "DELETE FROM CART WHERE CARTID = " + 2;
            SQLiteCommand querysCommand = new SQLiteCommand(querys, connection);

            SQLiteDataReader reader = querysCommand.ExecuteReader();
            this.Refresh();
            Refresh();
            this.Hide();
            Form8 ss = new Form8();
            ss.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
        }
    }
}
