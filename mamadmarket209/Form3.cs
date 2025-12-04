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
    public partial class Form3 : Form
    {
        public Form3()
        {
            InitializeComponent();
        }

        private void Form3_Load(object sender, EventArgs e)
        {
            this.Name = "sign in";
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string connectionString = "Data Source=mmdmarket.db;Version=3;";
            SQLiteConnection connection = new SQLiteConnection(connectionString);
            var passcodes = new ArrayList();
            string query = "SELECT PASSWORD FROM User";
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
                User user = new User();

                string pss = i;
                //MessageBox.Show("" + pss);
                if (textBox2.Text == pss)
                {
                    this.Close();
                    break;
                }
                else
                {
                    label4.Text = "password is wrong !";
                }
            }
        }
    }
}
