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
using System.Xml.Linq;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace JatiHotel
{
    public partial class FormMasterRoom : Form
    {
        int id;
        public FormMasterRoom()
        {
            InitializeComponent();
        }

        private void FormMasterRoom_Load(object sender, EventArgs e)
        {
            btnInsert.Enabled = true;
            btnCancel.Enabled = false;
            btnDelete.Enabled = false;
            btnUpdate.Enabled = false;
            getData();
            fillCombo();

        }

        void getData()
        {
            using (SqlConnection con = Koneksi.GetConnection())
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Room", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvData.DataSource = dt;
            }
            txtFloor.Clear();
            txtNumber.Clear();
            rtxtDescription.Clear();
        }
        void fillCombo()
        {
            using (SqlConnection con = Koneksi.GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT ID, Name FROM RoomType", con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbType.DataSource = dt;
                cmbType.DisplayMember = "Name"; 
                cmbType.ValueMember = "ID";   
            }
        }


        private void btnInsert_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = Koneksi.GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO Room (RoomTypeID, RoomNumber, RoomFloor, Description) VALUES (@type, @number, @floor, @description)", con);
                cmd.Parameters.AddWithValue("@type", cmbType.SelectedValue);
                cmd.Parameters.AddWithValue("@number", txtNumber.Text);
                cmd.Parameters.AddWithValue("@floor", txtFloor.Text);
                cmd.Parameters.AddWithValue("@description", rtxtDescription.Text);
                cmd.ExecuteNonQuery();

            }
            getData();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = Koneksi.GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("UPDATE Room SET RoomTypeID=@type, RoomNumber=@number, RoomFloor=@floor, Description=@description WHERE ID=@id", con);
                cmd.Parameters.AddWithValue("@type", cmbType.SelectedValue);
                cmd.Parameters.AddWithValue("@number", txtNumber.Text);
                cmd.Parameters.AddWithValue("@floor", txtFloor.Text);
                cmd.Parameters.AddWithValue("@description", rtxtDescription.Text);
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
                cmbType.SelectedValue = dgvData.Rows[e.RowIndex].Cells["RoomTypeID"].Value;
                txtNumber.Text = dgvData.Rows[e.RowIndex].Cells[2].Value.ToString();
                txtFloor.Text = dgvData.Rows[e.RowIndex].Cells[3].Value.ToString();
                rtxtDescription.Text = dgvData.Rows[e.RowIndex].Cells[4].Value.ToString();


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
                    SqlCommand cmd = new SqlCommand("DELETE Room WHERE ID=@id", con);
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

    }
}
