using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;

namespace mamadmarket209
{
    class User
    {
        public string connectionString = "Data Source=mmdmarket.db;Version=3;";
        public string name;
        public string family;
        public string age;
        public string password;
        public Boolean logged_in = false;

        public void processor(string first, string second, string third, string forth)
        {
            name = first;
            family = second;
            age = third;
            password = forth;
            logged_in = true;
        }

        public void save_process()
        {
            string connectionString = "Data Source=mmdmarket.db;Version=3;";
            SQLiteConnection connection = new SQLiteConnection(connectionString);
            string insertSql = ("INSERT INTO User (Name,L_Name,Age,Password) VALUES ('" + name + "','" + family + "','" + age + "','" + password + "')");
            SQLiteCommand insertCommand = new SQLiteCommand(insertSql, connection);

            connection.Open();
            int rowsAffected = insertCommand.ExecuteNonQuery();
        }
        internal void save()
        {
            throw new NotImplementedException();
        }
        public void remove_user(int id)
        {
            SQLiteConnection new_connection = new SQLiteConnection(connectionString);
            new_connection.Open();
            string query = "DELETE FROM User WHERE ID = " + id;
            SQLiteCommand deletecommand = new SQLiteCommand(query, new_connection);
            int rowsAffected = deletecommand.ExecuteNonQuery();
            new_connection.Close();
        }
    }
}
