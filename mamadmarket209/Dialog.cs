using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Data.SQLite;

namespace mamadmarket209
{
    class dialog
    {
        public int first;
        public string second;
        public string third;

        public void new_dialog(int id)
        {
            string newconnectionString = "Data Source=mmdmarket.db;Version=3;";
            SQLiteConnection new_connection = new SQLiteConnection(newconnectionString);
            new_connection.Open();
            string query = "UPDATE DIALOG SET FIRST = " + Convert.ToInt32(id);
            SQLiteCommand queryCommand = new SQLiteCommand(query, new_connection);

            SQLiteDataReader reader_1 = queryCommand.ExecuteReader();
            new_connection.Close();
        }
    }
}
