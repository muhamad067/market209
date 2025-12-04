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
    public partial class Form11 : Form
    {
        public Form11()
        {
            InitializeComponent();
        }

        private void Form10_Load(object sender, EventArgs e)
        {
            DataTable dataTable = new DataTable();
            DataColumn[] columns = { new DataColumn(" "), new DataColumn("- "), new DataColumn(" -"), new DataColumn(" - ") };
            dataTable.Columns.AddRange(columns);


            string connectionString = "Data Source=mmdmarket.db;Version=3;";
            SQLiteConnection connection = new SQLiteConnection(connectionString);
            var ids = new ArrayList();

            string querys = "SELECT ID FROM Admin ";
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
                string query = "SELECT * FROM ADMIN WHERE ID = " + Convert.ToInt32(k);
                SQLiteCommand queryCommand = new SQLiteCommand(query, new_connection);

                SQLiteDataReader reader_1 = queryCommand.ExecuteReader();

                var name = new ArrayList();
                var password = new ArrayList();
                var email = new ArrayList();
                while (reader_1.Read())
                {
                    name.Add((string)reader_1["username"]);
                    password.Add((string)reader_1["password"]);
                    email.Add((string)reader_1["email"]);
                }
                string rname = "";
                string rpassowrd = "";
                string remail = "";
                foreach (string i in name)
                {
                    rname = i;
                }
                foreach (string inc in password)
                {
                    rpassowrd = inc;
                }
                foreach (string inct in email)
                {
                    remail = inct;
                }
                connection.Close();
                Object[] row1 = { "ID", k };
                Object[] row2 = { "Name", rname };
                Object[] row3 = { "Password", rpassowrd };
                Object[] row4 = { "Email", remail };
                Object[] row5 = { " " };
                dataTable.Rows.Add(row1);
                dataTable.Rows.Add(row2);
                dataTable.Rows.Add(row3);
                dataTable.Rows.Add(row4);
                dataTable.Rows.Add(row5);
                comboBox1.Text = "1";

                new_connection.Close();
                dict.Add(Convert.ToInt32(k), "" + k);

            }
            comboBox1.DataSource = new BindingSource(dict, null);
            comboBox1.DisplayMember = "Value";
            comboBox1.ValueMember = "Key";





            dataGridView1.DataSource = dataTable;
        }

        private void button1_Click(object sender, EventArgs e)
        {

            int selected;
            bool parseOK = Int32.TryParse(comboBox1.SelectedValue.ToString(), out selected);
            Admin admin = new Admin();
            admin.remove_admin(selected);
            MessageBox.Show("done !");
            this.Refresh();
            Refresh();
            this.Hide();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Form10 form = new Form10();
            form.Show();
        }

        private void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
    }
}
