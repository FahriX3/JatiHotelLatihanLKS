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
    public partial class FormMasterItem : Form
    {
        int id;
        public FormMasterItem()
        {
            InitializeComponent();
        }

        void getData()
        {
            using (SqlConnection con = Koneksi.GetConnection())
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Item", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvData.DataSource = dt;
            }

            txtName.Clear();

        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = Koneksi.GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO Item (Name, RequestPrice, CompensationFee) VALUES (@name, @price, @fee)", con);
                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.Parameters.AddWithValue("@price", txtPrice.Text);
                cmd.Parameters.AddWithValue("@fee", txtFee.Text);
                cmd.ExecuteNonQuery();

            }
            getData();
        }

        private void FormMasterItem_Load(object sender, EventArgs e)
        {
            getData();
            dgvData.ClearSelection();
            btnInsert.Enabled = true;
            btnCancel.Enabled = false;
            btnDelete.Enabled = false;
            btnUpdate.Enabled = false;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = Koneksi.GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("UPDATE Item SET Name=@name, RequestPrice=@price, CompensationFee=@fee WHERE ID=@id" , con);
                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.Parameters.AddWithValue("@price", txtPrice.Text);
                cmd.Parameters.AddWithValue("@fee", txtFee.Text);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
        }

        private void dgvData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                id = Convert.ToInt32(dgvData.Rows[e.RowIndex].Cells[0].Value);
                txtName.Text = dgvData.Rows[e.RowIndex].Cells[1].Value.ToString();
                txtPrice.Text = dgvData.Rows[e.RowIndex].Cells[2].Value.ToString();
                txtFee.Text = dgvData.Rows[e.RowIndex].Cells[3].Value.ToString();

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
                    SqlCommand cmd = new SqlCommand("DELETE Item WHERE ID=@id", con);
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
