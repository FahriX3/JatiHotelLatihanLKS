using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Imaging;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JatiHotel
{
    public partial class FormCheckIn : Form
    {
        int reservationId = 0;
        public FormCheckIn()
        {
            InitializeComponent();
        }

        private void FormCheckIn_Load(object sender, EventArgs e)
        {
        }

        

        private void cbMale_CheckedChanged(object sender, EventArgs e)
        {
            if (cbMale.Checked)
            {
                cbFemale.Checked = false;
            }
        }

        private void cbFemale_CheckedChanged(object sender, EventArgs e)
        {
            if (cbFemale.Checked)
            {
                cbMale.Checked = false;
            }
            
        }

        private void btnCheckIn_Click(object sender, EventArgs e)
        {
            if (reservationId == 0)
            {
                MessageBox.Show("Cari booking code dulu, Bang!");
                return;
            }

            using (SqlConnection con = Koneksi.GetConnection())
            {
                con.Open();
                // Update waktu check-in ke database
                string query = "UPDATE ReservationRoom SET CheckInDateTime = GETDATE() WHERE ReservationID = @resId";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@resId", reservationId);

                cmd.ExecuteNonQuery();
                MessageBox.Show("Check-in Berhasil! Selamat beristirahat.");
                clearFields();
            }
        }

        void clearFields()
        {
            reservationId = 0;
            txtSearch.Clear();
            txtName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtAge.Clear();
            txtNIK.Clear();
            cbMale.Checked = false;
            cbFemale.Checked = false;
            dgvData.DataSource = null;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtSearch.Text))
            {
                MessageBox.Show("Masukkan Booking Code terlebih dahulu!");
                return;
            }

            using (SqlConnection con = Koneksi.GetConnection())
            {
                con.Open();
                // 1. Ambil data Customer & Reservation ID
                string queryRes = @"SELECT r.ID as ResID, c.* FROM Reservation r 
                            JOIN Customer c ON r.CustomerID = c.ID 
                            WHERE r.BookingCode = @code";

                SqlCommand cmdRes = new SqlCommand(queryRes, con);
                cmdRes.Parameters.AddWithValue("@code", txtSearch.Text);
                SqlDataReader dr = cmdRes.ExecuteReader();

                if (dr.Read())
                {
                    reservationId = Convert.ToInt32(dr["ResID"]);
                    txtName.Text = dr["Name"].ToString();
                    txtPhone.Text = dr["PhoneNumber"].ToString();
                    txtEmail.Text = dr["Email"].ToString();
                    txtAge.Text = dr["Age"].ToString();
                    txtNIK.Text = dr["NIK"].ToString();

                    // Set Gender Checkbox
                    string gender = dr["Gender"].ToString();
                    cbMale.Checked = (gender == "M");
                    cbFemale.Checked = (gender == "F");

                    dr.Close(); // Wajib tutup reader sebelum eksekusi query lain

                    // 2. Load data kamar ke DataGridView (dgvData)
                    string queryRoom = @"SELECT r.RoomNumber, rt.Name as RoomType, rr.CheckInDateTime, rr.CheckOutDateTime 
                                 FROM ReservationRoom rr
                                 JOIN Room r ON rr.RoomID = r.ID
                                 JOIN RoomType rt ON r.RoomTypeID = rt.ID
                                 WHERE rr.ReservationID = @resId";

                    SqlDataAdapter da = new SqlDataAdapter(queryRoom, con);
                    da.SelectCommand.Parameters.AddWithValue("@resId", reservationId);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvData.DataSource = dt;
                }
                else
                {
                    MessageBox.Show("Booking Code tidak ditemukan!");
                    clearFields();
                }
            }
        }
    }
}
