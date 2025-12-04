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
    public partial class Form6 : Form
    {
        public Form6()
        {
            InitializeComponent();
        }

        private void Form6_Load(object sender, EventArgs e)
        {
            string connectionString = "Data Source=mmdmarket.db;Version=3;";
            SQLiteConnection connection = new SQLiteConnection(connectionString);
            connection.Open();
            string querys = "SELECT * FROM USER WHERE ID = "+1 ;
            SQLiteCommand querysCommand = new SQLiteCommand(querys, connection);

            SQLiteDataReader reader = querysCommand.ExecuteReader();

            var name = new ArrayList();
            var l_name = new ArrayList();
            var age = new ArrayList();

            while (reader.Read())
            {
                name.Add((string)reader["name"]);
                l_name.Add((string)reader["l_name"]);
                age.Add((string)reader["age"]);
            }
            string rname = "";
            string rl_name = "";
            string rage = "";

            foreach (string i in name)
            {
                rname = i;
            }
            foreach (string inc in l_name)
            {
                rl_name = inc;
            }          
            foreach (string incta in age)
            {
                rage = incta;
            }
            richTextBox1.Text = "Name : " + rname;
            richTextBox2.Text = "Last name : " + rl_name;
            richTextBox3.Text = "Age : " + rage;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form1 form = new Form1();
            form.Show();
        }
    }
}
