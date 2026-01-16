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
    public partial class FormMasterFoodAndDrink : Form
    {
        string foto;
        int id;
        public FormMasterFoodAndDrink()
        {
            InitializeComponent();
        }
        void getData()
        {
            using (SqlConnection con = Koneksi.GetConnection())
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM FoodsAndDrinks", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvData.DataSource = dt;
            }

            txtName.Clear();

        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            string ekstensi = Path.GetExtension(foto);
            string unic = Guid.NewGuid().ToString() + ekstensi;
            File.Copy(foto, $@"../../Images/{unic}");

            using (SqlConnection con = Koneksi.GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO FoodsAndDrinks (Name, Type, Price, Photo) VALUES (@name, @type, @price, @photo)", con);
                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.Parameters.AddWithValue("@type", cmbType.Text);
                cmd.Parameters.AddWithValue("@price", txtPrice.Text);
                cmd.Parameters.AddWithValue("@photo", unic);
                cmd.ExecuteNonQuery();

            }
            getData();
        }

        private void FormMasterFoodAndDrink_Load(object sender, EventArgs e)
        {
            getData();
            btnInsert.Enabled = true;
            btnCancel.Enabled = false;
            btnDelete.Enabled = false;
            btnUpdate.Enabled = false;
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            string ekstensi = Path.GetExtension(foto);
            string unic = Guid.NewGuid().ToString() + ekstensi;
            File.Copy(foto, $@"../../Images/{unic}");

            using (SqlConnection con = Koneksi.GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("UPDATE FoodsAndDrinks SET Name=@name, Type=@type, Price=@price, Photo=@photo WHERE ID=@id", con);
                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.Parameters.AddWithValue("@type", cmbType.Text);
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
                    SqlCommand cmd = new SqlCommand("DELETE FoodsAndDrinks WHERE ID=@id", con);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
            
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

        private void btnCancel_Click(object sender, EventArgs e)
        {
            getData();
            btnInsert.Enabled = true;
            btnCancel.Enabled = false;
            btnDelete.Enabled = false;
            btnUpdate.Enabled = false;
        }
    }
}
