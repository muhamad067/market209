using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Collections;
using System.Data.SQLite;

namespace mamadmarket209
{
    public partial class Form7 : Form
    {
        public Form7()
        {
            InitializeComponent();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=mmdmarket.db;Version=3;";
            SQLiteConnection connection = new SQLiteConnection(connectionString);
            var passcodes = new ArrayList();
            string query = "SELECT PASSWORD FROM Admin";
            SQLiteCommand queryCommand = new SQLiteCommand(query, connection);

            connection.Open();
            SQLiteDataReader reader = queryCommand.ExecuteReader();
            while (reader.Read())
            {
                passcodes.Add(reader["password"]);
            }
            connection.Close();

            foreach (string i in passcodes)
            {
                if (textBox2.Text == i)
                {
                    Form9 form = new Form9();
                    form.Show();
                    this.Close();
                }
                else
                {
                    label3.Text = "password is wrong !";
                }
            }
        }

        private void Form7_Load(object sender, EventArgs e)
        {

        }
    }
}
