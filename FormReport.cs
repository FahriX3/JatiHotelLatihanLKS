using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JatiHotel
{
    public partial class FormReport : Form
    {
        public FormReport()
        {
            InitializeComponent();
        }

        private void FormReport_Load(object sender, EventArgs e)
        {
            cbToday.Checked = true;
            dtpToday.Value = DateTime.Now;
            dtpForm1.Value = DateTime.Now;
            dtpFormTo.Value = DateTime.Now;
            dtpForm1.Enabled = false;
            dtpFormTo.Enabled = false;
        }

        private void dtpToday_ValueChanged(object sender, EventArgs e)
        {

        }

        private void cbToday_CheckedChanged(object sender, EventArgs e)
        {
            if (cbToday.Checked)
            {
                cbForm.Checked = false;
                dtpToday.Enabled = true;
                dtpForm1.Enabled = false;
                dtpFormTo.Enabled = false;
            }
        }

        private void cbForm_CheckedChanged(object sender, EventArgs e)
        {
            if (cbForm.Checked)
            {
                cbToday.Checked = false;
                dtpToday.Enabled = false;
                dtpForm1.Enabled = true;
                dtpFormTo.Enabled = true;
            }
        }

        private void btnPreview_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = Koneksi.GetConnection())
            {
                con.Open();
                string query = @"SELECT rr.CheckInDateTime, c.Name as CustomerName, r.RoomNumber, rt.Name as RoomType, rr.DurationNights
                         FROM ReservationRoom rr
                         JOIN Reservation res ON rr.ReservationID = res.ID
                         JOIN Customer c ON res.CustomerID = c.ID
                         JOIN Room r ON rr.RoomID = r.ID
                         JOIN RoomType rt ON r.RoomTypeID = rt.ID
                         WHERE ";

                SqlCommand cmd = new SqlCommand();
                cmd.Connection = con;

                if (cbToday.Checked)
                {
                    query += "CAST(rr.CheckInDateTime AS DATE) = @dateToday";
                    cmd.Parameters.AddWithValue("@dateToday", dtpToday.Value.Date);
                }
                else if (cbForm.Checked)
                {
                    query += "CAST(rr.CheckInDateTime AS DATE) BETWEEN @dateStart AND @dateEnd";
                    cmd.Parameters.AddWithValue("@dateStart", dtpForm1.Value.Date);
                    cmd.Parameters.AddWithValue("@dateEnd", dtpFormTo.Value.Date);
                }
                else
                {
                    MessageBox.Show("Pilih salah satu opsi laporan dulu, Bang!");
                    return;
                }

                cmd.CommandText = query;
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                if (dt.Rows.Count > 0)
                {
                    dgvData.DataSource = dt;

                    dgvData.Columns["CheckInDateTime"].HeaderText = "Tanggal Check-In";
                    dgvData.Columns["CustomerName"].HeaderText = "Nama Tamu";
                    dgvData.Columns["RoomNumber"].HeaderText = "No. Kamar";
                    dgvData.Columns["RoomType"].HeaderText = "Tipe Kamar";
                    dgvData.Columns["DurationNights"].HeaderText = "Durasi (Malam)";

                    dgvData.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                }
                else
                {
                    dgvData.DataSource = null;
                    MessageBox.Show("Tidak ada data check-in pada periode tersebut.");
                }
            }
        }
    }
}
