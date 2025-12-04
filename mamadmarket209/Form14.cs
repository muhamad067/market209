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
    public partial class Form14 : Form
    {
        public Form14()
        {
            InitializeComponent();
        }
        int rid = 1;
        private void Form14_Load(object sender, EventArgs e)
        {
            string newconnectionString = "Data Source=mmdmarket.db;Version=3;";
            SQLiteConnection conn = new SQLiteConnection(newconnectionString);
            conn.Open();
            string qu = "SELECT FIRST FROM DIALOG";
            SQLiteCommand quer = new SQLiteCommand(qu, conn);

            SQLiteDataReader reader_3 = quer.ExecuteReader();
            var ids = new ArrayList();
            while (reader_3.Read())
            {
                ids.Add((string)reader_3["first"]);
            }

            string idss = "";

            foreach (string inc in ids)
            {
                idss = inc;
            }
            int id = Convert.ToInt32(idss);
            rid = id;
            conn.Close();

            SQLiteConnection new_connection = new SQLiteConnection(newconnectionString);
            new_connection.Open();
            string query = "SELECT * FROM Product WHERE ID = " + id;
            SQLiteCommand queryCommand = new SQLiteCommand(query, new_connection);

            SQLiteDataReader reader_1 = queryCommand.ExecuteReader();

            var name = new ArrayList();
            var size = new ArrayList();
            var color = new ArrayList();
            var amount = new ArrayList();
            var price = new ArrayList();

            while (reader_1.Read())
            {
                name.Add((string)reader_1["name"]);
                size.Add((string)reader_1["size"]);
                color.Add((string)reader_1["color"]);
                amount.Add((string)reader_1["amount"]);
                price.Add((string)reader_1["price"]);
            }
            string rname = "";
            string rsize = "";
            string rcolor = "";
            string ramount = "";
            string rprice = "";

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
            

            textBox1.Text = rname;
            textBox2.Text = rsize;
            textBox3.Text = rcolor;
            textBox4.Text = ramount;
            textBox5.Text = rprice;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            Product product = new Product();
            product.edit_product(rid, textBox1.Text, textBox2.Text, textBox3.Text, textBox4.Text, textBox5.Text);
            this.Close();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
