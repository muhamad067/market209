using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;


namespace mamadmarket209
{
    class Product
    {
        public string connectionString = "Data Source=mmdmarket.db;Version=3;";
        //product ID will be assigned automatically
        public string name;
        public int size;
        public string color;
        public int amount;
        public int price;

        public void delete_product(int id)
        {
            SQLiteConnection new_connection = new SQLiteConnection(connectionString);
            new_connection.Open();
            string query = "DELETE FROM Product WHERE ID = " + id;
            SQLiteCommand deletecommand = new SQLiteCommand(query, new_connection);
            int rowsAffected = deletecommand.ExecuteNonQuery();
            new_connection.Close();
        }

        public void edit_product(int id, string first, string second, string third, string forth, string fifth)
        {
            SQLiteConnection new_connection = new SQLiteConnection(connectionString);
            new_connection.Open();
            string query = "UPDATE PRODUCT SET NAME = '" + first + "' WHERE ID = " + id;
            string query_1 = "UPDATE PRODUCT SET SIZE = '" + second + "' WHERE ID = " + id;
            string query_2 = "UPDATE PRODUCT SET COLOR = '" + third + "' WHERE ID = " + id;
            string query_3 = "UPDATE PRODUCT SET AMOUNT = '" + forth + "' WHERE ID = " + id;
            string query_4 = "UPDATE PRODUCT SET PRICE = '" + fifth + "' WHERE ID = " + id;


            SQLiteCommand updata_1 = new SQLiteCommand(query, new_connection);
            SQLiteCommand update_2 = new SQLiteCommand(query_1, new_connection);
            SQLiteCommand update_3 = new SQLiteCommand(query_2, new_connection);
            SQLiteCommand update_4 = new SQLiteCommand(query_3, new_connection);
            SQLiteCommand update_5 = new SQLiteCommand(query_4, new_connection);

            int rowsAffected_1 = updata_1.ExecuteNonQuery();
            int rowsAffected_2 = update_2.ExecuteNonQuery();
            int rowsAffected_3 = update_3.ExecuteNonQuery();
            int rowsAffected_4 = update_4.ExecuteNonQuery();
            int rowsAffected_5 = update_5.ExecuteNonQuery();

            new_connection.Close();
        }
        public void create_product(string first, string second, string third, string forth, string fifth, string sixth)
        {

            SQLiteConnection connection = new SQLiteConnection(connectionString);
            connection.Open();
            string insertSql = ("INSERT INTO Product (NAME,SIZE,COLOR,AMOUNT,PRICE,PIC) VALUES ('" + first + "','" + second + "','" + third + "','" + forth + "','" + fifth + "','" + sixth + "')");
            SQLiteCommand insertcommand = new SQLiteCommand(insertSql, connection);
            int rowsAffected = insertcommand.ExecuteNonQuery();
            connection.Close();
        }
    }
}
