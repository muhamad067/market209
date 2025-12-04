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
    public partial class Form5 : Form
    {
        public Form5()
        {
            InitializeComponent();
        }
        int product = 0;
        int price = 500000;
        private void Form5_Load(object sender, EventArgs e)
        {

            string newconnectionString = "Data Source=mmdmarket.db;Version=3;";
            SQLiteConnection new_connection = new SQLiteConnection(newconnectionString);
            new_connection.Open();
            string query = "SELECT FIRST FROM DIALOG";
            SQLiteCommand queryCommand = new SQLiteCommand(query, new_connection);

            SQLiteDataReader reader_1 = queryCommand.ExecuteReader();
            var ids = new ArrayList();
            while (reader_1.Read())
            {
                ids.Add((string)reader_1["first"]);
            }

            string id = "";

            foreach (string inc in ids)
            {
                id = inc;
            }
            product = Convert.ToInt32(id);
            new_connection.Close();


            string connectionString = "Data Source=mmdmarket.db;Version=3;";
            SQLiteConnection connection = new SQLiteConnection(connectionString);
            connection.Open();
            string querys = "SELECT * FROM Product WHERE ID = " + id;
            SQLiteCommand querysCommand = new SQLiteCommand(querys, connection);

            SQLiteDataReader reader = querysCommand.ExecuteReader();

            var name = new ArrayList();
            var size = new ArrayList();
            var color = new ArrayList();
            var amount = new ArrayList();
            var price = new ArrayList();
            var pic = new ArrayList();
            var disc = new ArrayList();

            while (reader.Read())
            {
                name.Add((string)reader["name"]);
                size.Add((string)reader["size"]);
                color.Add((string)reader["color"]);
                amount.Add((string)reader["amount"]);
                price.Add((string)reader["price"]);              
                pic.Add((string)reader["pic"]);
                disc.Add((string)reader["disc"]);
            }
            string rname = "";
            string rsize = "";
            string rcolor = "";
            string ramount = "";
            string rprice = "";           
            string rpic = "";
            string rdisc = "";


            foreach (string i in name)
            {
                rname = i;
            }
            foreach (string inc in size)
            {
                rsize = inc;
            }
            foreach (string inct in color)
            {
                rcolor = inct;
            }
            foreach (string incta in amount)
            {
                ramount = incta;
            }
            foreach (string inctan in price)
            {
                rprice = inctan;
            }
           
            foreach (string inctance in pic)
            {
                rpic = inctance;
            }
            foreach (string inctancee in disc)
            {
                rdisc = inctancee;
            }


            pictureBox1.ImageLocation = rpic;
            richTextBox1.Text = rdisc;
            richTextBox2.Text = rname;
            checkBox1.Text = rcolor;
            richTextBox3.Text = "price : " + rprice + "$";
            checkBox2.Text = rsize;
            
        }

        private void button7_Click(object sender, EventArgs e)
        {
            int selected;
            bool parseOK = Int32.TryParse(comboBox1.SelectedItem.ToString(), out selected);
            Cart cart = new Cart();
            cart.new_cart(1, product, selected);
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            int selected;
            bool parseOK = Int32.TryParse(comboBox1.SelectedItem.ToString(), out selected);
            richTextBox4.Text = ("total price : " + (selected * price).ToString() + "$");
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Form4 product = new Form4();
            product.Show();
            this.Close();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            Form6 profile = new Form6();
            profile.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
           /* cartpage cart = new cartpage();
            cart.Show();*/
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form2 form = new Form2();
            form.Show();
        }
    }
}
