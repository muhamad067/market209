using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;

namespace mamadmarket209
{
    class Admin
    {
        public string connectionString = "Data Source=mmdmarket.db;Version=3;";
        public string username;
        public string email;
        public string password;

        public void processor(string first, string third, string forth)
        {
            username = first;
            email = third;
            password = forth;

        }

        public void add_admin(string first, string third, string forth)
        {

            SQLiteConnection connection = new SQLiteConnection(connectionString);
            connection.Open();
            string insertSql = ("INSERT INTO Admin (USERNAME,PASSWORD,EMAIL) VALUES ('" + first + "'," + third + ",'" + forth + "')");
            SQLiteCommand deletecommand = new SQLiteCommand(insertSql, connection);
            int rowsAffected = deletecommand.ExecuteNonQuery();
            connection.Close();
        }
        public void remove_admin(int id)
        {
            SQLiteConnection new_connection = new SQLiteConnection(connectionString);
            new_connection.Open();
            string query = "DELETE FROM ADMIN WHERE ID = " + id;
            SQLiteCommand deletecommand = new SQLiteCommand(query, new_connection);
            int rowsAffected = deletecommand.ExecuteNonQuery();
            new_connection.Close();
        }
    }
}
