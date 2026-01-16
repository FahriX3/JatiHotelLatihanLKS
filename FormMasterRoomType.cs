using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JatiHotel
{
    public partial class FormMasterRoomType : Form
    {
        int id;
        string foto;
        public FormMasterRoomType()
        {
            InitializeComponent();
        }

        private void FormMasterRoomType_Load(object sender, EventArgs e)
        {
            getData();
            btnInsert.Enabled = true;
            btnCancel.Enabled = false;
            btnDelete.Enabled = false;
            btnUpdate.Enabled = false;
        }

        void getData()
        {
            using (SqlConnection con = Koneksi.GetConnection())
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM RoomType", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvData.DataSource = dt;
            }
            txtName.Clear();
            txtPrice.Clear();
            nudCap.Value = 0;
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            string ekstensi = Path.GetExtension(foto);
            string unic = Guid.NewGuid().ToString() + ekstensi;
            File.Copy(foto, $@"../../Images/{unic}");

            using (SqlConnection con = Koneksi.GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO RoomType (Name, Capacity, RoomPrice, Photo) VALUES (@name, @cap, @price, @photo)", con);
                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.Parameters.AddWithValue("@cap", nudCap.Value);
                cmd.Parameters.AddWithValue("@price", txtPrice.Text);
                cmd.Parameters.AddWithValue("@photo", unic);
                cmd.ExecuteNonQuery();

            }
            getData();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string ekstensi = Path.GetExtension(foto);
            string unic = Guid.NewGuid().ToString() + ekstensi;
            string tujuan = $@"../../Images/{unic}";
            File.Copy(foto, tujuan);

            using (SqlConnection con = Koneksi.GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("UPDATE RoomType SET Name=@name, Capacity=@cap, RoomPrice=@price, Photo=@photo WHERE ID=@id", con);
                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.Parameters.AddWithValue("@cap", nudCap.Value);
                cmd.Parameters.AddWithValue("@price", txtPrice.Text);
                cmd.Parameters.AddWithValue("@photo", unic);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
            getData();
        }

        private void dgvData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                id = Convert.ToInt32(dgvData.Rows[e.RowIndex].Cells[0].Value);
                txtName.Text = dgvData.Rows[e.RowIndex].Cells[1].Value.ToString();
                nudCap.Value = Convert.ToInt32(dgvData.Rows[e.RowIndex].Cells[2].Value);
                txtPrice.Text = dgvData.Rows[e.RowIndex].Cells[3].Value.ToString();
                string fotodb = dgvData.Rows[e.RowIndex].Cells[4].Value.ToString();

                pictureBox1.ImageLocation = $@"../../Images/{fotodb}";

                btnInsert.Enabled = false;
                btnCancel.Enabled = true;
                btnDelete.Enabled = true;
                btnUpdate.Enabled = true;
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DialogResult ds = MessageBox.Show("Anda yakin ingin menghapus?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);

            if (ds == DialogResult.Yes)
            {
                using (SqlConnection con = Koneksi.GetConnection())
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("DELETE RoomType WHERE ID=@id", con);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
            getData();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            dgvData.ClearSelection();
            btnInsert.Enabled = true;
            btnCancel.Enabled = false;
            btnDelete.Enabled = false;
            btnUpdate.Enabled = false;
            getData();
        }

        private void btnBrowse_Click(object sender, EventArgs e)
        {
            OpenFileDialog open = new OpenFileDialog();
            open.Filter = "Image Files|*.jpg;*.jpeg;*.png;";

            if (open.ShowDialog() == DialogResult.OK)
            {
                foto = open.FileName;
                pictureBox1.ImageLocation = foto;

            }
        }
    }
}
