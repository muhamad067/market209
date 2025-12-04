using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;

namespace mamadmarket209
{
    class Cart
    {
        public int user_id;
        public int product_id;
        public int amount;

        public void new_cart(int user, int product, int amounts)
        {
            string newconnectionString = "Data Source=mmdmarket.db;Version=3;";
            SQLiteConnection new_connection = new SQLiteConnection(newconnectionString);
            new_connection.Open();
            string query = "INSERT INTO CART(USERID,PRODUCTID,AMOUNT) VALUES(" + user + "," + product + "," + amounts + ")";
            SQLiteCommand queryCommand = new SQLiteCommand(query, new_connection);

            SQLiteDataReader reader_1 = queryCommand.ExecuteReader();
        }
    }
}
