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
    public partial class Form12 : Form
    {
        public Form12()
        {
            InitializeComponent();
        }

        private void button2_Click(object sender, EventArgs e)
        {

            int selected;
            bool parseOK = Int32.TryParse(comboBox1.SelectedValue.ToString(), out selected);
            User users = new User();
            users.remove_user(selected);
            MessageBox.Show("done !");
            this.Refresh();
            Refresh();
            this.Hide();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form2 form = new Form2();
            form.Show();
        }

        private void Form12_Load(object sender, EventArgs e)
        {
            DataTable dataTable = new DataTable();
            DataColumn[] columns = { new DataColumn(" "), new DataColumn("- "), new DataColumn(" -"), new DataColumn(" - "), new DataColumn(",") };
            dataTable.Columns.AddRange(columns);


            string connectionString = "Data Source=mmdmarket.db;Version=3;";
            SQLiteConnection connection = new SQLiteConnection(connectionString);
            var ids = new ArrayList();

            string querys = "SELECT ID FROM User ";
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
                string newconnectionString = "Data Source=mmdmarket.db;Version=3;";
                SQLiteConnection new_connection = new SQLiteConnection(newconnectionString);
                new_connection.Open();
                string query = "SELECT * FROM USER WHERE ID = " + Convert.ToInt32(k);
                SQLiteCommand queryCommand = new SQLiteCommand(query, new_connection);

                SQLiteDataReader reader_1 = queryCommand.ExecuteReader();

                var name = new ArrayList();
                var lname = new ArrayList();
                var age = new ArrayList();
                var password = new ArrayList();
                while (reader_1.Read())
                {
                    name.Add((string)reader_1["name"]);
                    lname.Add((string)reader_1["l_name"]);
                    age.Add((string)reader_1["age"]);
                    password.Add((string)reader_1["password"]);
                }
                string rname = "";
                string rlname = "";
                string rage = "";
                string rpassowrd = "";
                foreach (string i in name)
                {
                    rname = i;
                }
                foreach (string inct in lname)
                {
                    rlname = inct;
                }
                foreach (string inct in age)
                {
                    rage = inct;
                }
                foreach (string inc in password)
                {
                    rpassowrd = inc;
                }
                
                connection.Close();
                Object[] row1 = { "ID", k };
                Object[] row2 = { "Name", rname };
                Object[] row3 = { "L-Name", rlname };
                Object[] row4 = { "Age", rage };
                Object[] row5 = { "Password", rpassowrd };
                Object[] row6 = { " " };
                dataTable.Rows.Add(row1);
                dataTable.Rows.Add(row2);
                dataTable.Rows.Add(row3);
                dataTable.Rows.Add(row4);
                dataTable.Rows.Add(row5);
                dataTable.Rows.Add(row6);
                comboBox1.Text = "1";

                new_connection.Close();
                dict.Add(Convert.ToInt32(k), "" + k);

            }
            comboBox1.DataSource = new BindingSource(dict, null);
            comboBox1.DisplayMember = "Value";
            comboBox1.ValueMember = "Key";





            dataGridView1.DataSource = dataTable;
        }
    }
}
