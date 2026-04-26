using MySql.Data.MySqlClient;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Text;

namespace Hotel_Management_Systems
{
    internal class Function
    {
        public MySqlConnection getConnection()
        {
            return new MySqlConnection("server=localhost;database=myhotel_db;uid=root;pwd=;");
        }

        // existing methods mo
        public DataSet getData(string query = "select * from rooms")
        {
            MySqlConnection con = getConnection();
            MySqlCommand cmd = new MySqlCommand(query, con);
            MySqlDataAdapter da = new MySqlDataAdapter(cmd);
            DataSet ds = new DataSet();

            da.Fill(ds);
            return ds;
        }
        public void setData(string query, string message)
        {
            MySqlConnection con = getConnection();
            MySqlCommand cmd = new MySqlCommand();

            cmd.Connection = con;
            cmd.CommandText = query;

            try
            {
                con.Open();
                cmd.ExecuteNonQuery();
                MessageBox.Show(message, "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                con.Close();
            }
        }
    }
}
