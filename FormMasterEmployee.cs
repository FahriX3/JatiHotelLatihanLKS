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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;
using System.Xml.Linq;
using System.IO;

namespace JatiHotel
{
    public partial class FormMasterEmployee : Form
    {
        string foto;
        int id;
        public FormMasterEmployee()
        {
            InitializeComponent();
        }

        void fillCombo()
        {
            using (SqlConnection con = Koneksi.GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT ID, Name FROM Job", con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbJob.DataSource = dt;
                cmbJob.DisplayMember = "Name";
                cmbJob.ValueMember = "ID";
            }
        }

        void getData()
        {
            using (SqlConnection con = Koneksi.GetConnection())
            {
                con.Open();
                SqlDataAdapter da = new SqlDataAdapter("SELECT * FROM Employee", con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvData.DataSource = dt;
            }
            txtAddress.Clear();
            txtCPassword.Clear();
            txtEmail.Clear();
            txtName.Clear();
            txtPassword.Clear();
            txtUsername.Clear();
        }

        private void btnInsert_Click(object sender, EventArgs e)
        {
            if (txtPassword.Text != txtCPassword.Text)
            {
                MessageBox.Show("Password dan konfirmasi tidak cocok");
                return;
            }

            string ekstensi = Path.GetExtension(foto);
            string unic = Guid.NewGuid().ToString() + ekstensi;

            File.Copy(foto, $@"../../Images/{unic}");

            using (SqlConnection con = Koneksi.GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("INSERT INTO Employee (Username, Password, Name, Email, Address, DateOfBirth, JobID, Photo) VALUES (@user, @pw, @name, @email, @addres, @date, @job, @photo)", con);
                cmd.Parameters.AddWithValue("@user", txtUsername.Text);
                cmd.Parameters.AddWithValue("@pw", txtPassword.Text);
                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.Parameters.AddWithValue("@email", txtEmail.Text);
                cmd.Parameters.AddWithValue("@addres", txtAddress.Text);
                cmd.Parameters.AddWithValue("@date", dateTimePicker1.Value);
                cmd.Parameters.AddWithValue("@job", cmbJob.SelectedValue);
                cmd.Parameters.AddWithValue("@photo", unic);
                cmd.ExecuteNonQuery();

            }
            getData();
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (txtPassword.Text != txtCPassword.Text)
            {
                MessageBox.Show("Password dan konfirmasi tidak cocok");
                return;
            }

            string ekstensi = Path.GetExtension(foto);
            string unic = Guid.NewGuid().ToString() + ekstensi;

            File.Copy(foto, $@"../../Images/{unic}");
            using (SqlConnection con = Koneksi.GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("UPDATE Employee SET Username=@user, Password=@pw, Name=@name, Email=@email, Address=@addres, DateOfBirth=@date, JobID=@job, Photo=@photo WHERE ID=@id", con);
                cmd.Parameters.AddWithValue("@user", txtUsername.Text);
                cmd.Parameters.AddWithValue("@pw", txtPassword.Text);
                cmd.Parameters.AddWithValue("@name", txtName.Text);
                cmd.Parameters.AddWithValue("@email", txtEmail.Text);
                cmd.Parameters.AddWithValue("@addres", txtAddress.Text);
                cmd.Parameters.AddWithValue("@date", dateTimePicker1.Value);
                cmd.Parameters.AddWithValue("@job", cmbJob.SelectedValue);
                cmd.Parameters.AddWithValue("@photo", unic);
                cmd.Parameters.AddWithValue("@id", id);
                cmd.ExecuteNonQuery();
            }
            getData();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            DialogResult ds = MessageBox.Show("Anda yakin ingin menghapus?", "Konfirmasi", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            
            if (ds == DialogResult.Yes)
            {
                using (SqlConnection con = Koneksi.GetConnection())
                {
                    con.Open();
                    SqlCommand cmd = new SqlCommand("DELETE Employee WHERE ID=@id", con);
                    cmd.Parameters.AddWithValue("@id", id);
                    cmd.ExecuteNonQuery();
                }
            }
            
            getData();
        }

        private void dgvData_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            id = Convert.ToInt32(dgvData.Rows[e.RowIndex].Cells[0].Value);
            txtUsername.Text = dgvData.Rows[e.RowIndex].Cells[1].Value.ToString();
            txtPassword.Text = dgvData.Rows[e.RowIndex].Cells[2].Value.ToString();
            txtName.Text = dgvData.Rows[e.RowIndex].Cells[3].Value.ToString();
            txtEmail.Text = dgvData.Rows[e.RowIndex].Cells[4].Value.ToString();
            txtAddress.Text = dgvData.Rows[e.RowIndex].Cells[5].Value.ToString();
            dateTimePicker1.Value = (DateTime)dgvData.Rows[e.RowIndex].Cells[6].Value;
            cmbJob.SelectedValue = dgvData.Rows[e.RowIndex].Cells["JobID"].Value;
            string fotodb = dgvData.Rows[e.RowIndex].Cells["Photo"].Value.ToString();

            pictureBox1.ImageLocation = $@"../../Images/{fotodb}";


            btnInsert.Enabled = false;
            btnCancel.Enabled = true;
            btnDelete.Enabled = true;
            btnUpdate.Enabled = true;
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

        private void FormMasterEmployee_Load(object sender, EventArgs e)
        {
            getData();
            dgvData.ClearSelection();
            btnInsert.Enabled = true;
            btnCancel.Enabled = false;
            btnDelete.Enabled = false;
            btnUpdate.Enabled = false;
            fillCombo();
        }

        private void btnBrowese_Click(object sender, EventArgs e)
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
