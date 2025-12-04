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
    public partial class Form13 : Form
    {
        public Form13()
        {
            InitializeComponent();
        }
        string connectionString = "Data Source=mmdmarket.db;Version=3;";

        private void Form13_Load(object sender, EventArgs e)
        {

            DataTable dataTable = new DataTable();
            DataColumn[] columns = { new DataColumn(" "), new DataColumn("- "), new DataColumn(" -"), new DataColumn(" - "), new DataColumn("- -"), new DataColumn(" - -") };
            dataTable.Columns.AddRange(columns);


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
            var dict = new Dictionary<int, string>();

            foreach (var k in ids)
            {
                string newconnectionString = "Data Source= mmdmarket.db; Version = 3 ";
                SQLiteConnection new_connection = new SQLiteConnection(newconnectionString);
                new_connection.Open();
                string query = "SELECT * FROM Product WHERE ID = " + Convert.ToInt32(k);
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

                connection.Close();
                Object[] row1 = { "ID", k };
                Object[] row2 = { "Name", rname };
                Object[] row3 = { "Size", rsize };
                Object[] row4 = { "Color", rcolor };
                Object[] row5 = { "Amount", ramount };
                Object[] row6 = { "Price", rprice };
                Object[] row7 = { " " };

                dataTable.Rows.Add(row1);
                dataTable.Rows.Add(row2);
                dataTable.Rows.Add(row3);
                dataTable.Rows.Add(row4);
                dataTable.Rows.Add(row5);
                dataTable.Rows.Add(row6);
                dataTable.Rows.Add(row7);

                new_connection.Close();
                dict.Add(Convert.ToInt32(k), "" + k);
            }

            comboBox1.DataSource = new BindingSource(dict, null);
            comboBox1.DisplayMember = "Value";
            comboBox1.ValueMember = "Key";

            comboBox2.DataSource = new BindingSource(dict, null);
            comboBox2.DisplayMember = "Value";
            comboBox2.ValueMember = "Key";

            dataGridView1.DataSource = dataTable;


        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void button3_Click(object sender, EventArgs e)
        {
            int selected;
            bool parseOK = Int32.TryParse(comboBox2.SelectedValue.ToString(), out selected);
            dialog di = new dialog();
            di.new_dialog(selected);
            Form14 edit = new Form14();
            edit.Show();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            int selected;
            bool parseOK = Int32.TryParse(comboBox1.SelectedValue.ToString(), out selected);
            Product product = new Product();
            product.delete_product(selected);
            MessageBox.Show("done !");
            this.Refresh();
            Refresh();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form15 form = new Form15();
            form.Show();
        }
    }
}
