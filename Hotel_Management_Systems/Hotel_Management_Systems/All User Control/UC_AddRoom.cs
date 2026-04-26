using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Hotel_Management_Systems.All_User_Control
{
    public partial class UC_AddRoom : UserControl
    {
        Function fn = new Function();
        string query;
        public UC_AddRoom()
        {
            InitializeComponent();
        }

        private void UC_AddRoom_Load(object sender, EventArgs e)
        {
            query = "select * from rooms";
            DataSet ds = fn.getData(query);
            DataGridView1.DataSource = ds.Tables[0];
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            SaveData();
        }

        private void SaveData()
        {
            string connStr = "server=localhost;user id=root;password=;database=myhotel_db;";

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();

                string query = "INSERT INTO rooms (roomNo, roomType, Bed, Price) VALUES (@roomNo, @roomType, @Bed, @Price)";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@roomNo", txtRoomNo.Text);
                    cmd.Parameters.AddWithValue("@roomType", cmbType.Text);
                    cmd.Parameters.AddWithValue("@Bed", cmbBed.Text);
                    cmd.Parameters.AddWithValue("@Price", txtPrice.Text);

                    cmd.ExecuteNonQuery();
                }

                MessageBox.Show("Data saved successfully!");
                txtRoomNo.Clear();
                cmbType.SelectedIndex = -1;
                cmbBed.SelectedIndex = -1;
                txtPrice.Clear();

            }
            LoadData();
        }

        private void LoadData()
        {
            string connStr = "server=localhost;user id=root;password=;database=myhotel_db;";

            using (MySqlConnection conn = new MySqlConnection(connStr))
            {
                conn.Open();

                string query = "SELECT roomNo, roomType, Bed, Price FROM rooms";

                using (MySqlDataAdapter da = new MySqlDataAdapter(query, conn))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    DataGridView1.DataSource = dt;
                }
            }
        }

        private void UC_AddRoom_Leave(object sender, EventArgs e)
        {
        }
    }
}
