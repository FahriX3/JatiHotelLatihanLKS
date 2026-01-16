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
    public partial class FormCheckOut : Form
    {
        public FormCheckOut()
        {
            InitializeComponent();
        }
        DataTable dtItemCheckout = new DataTable();
        private void FormCheckOut_Load(object sender, EventArgs e)
        {
            setupTable();
            fillComboRoom();
            fillComboItem();
            fillComboItemStatus();
        }

        void setupTable()
        {
            if (dtItemCheckout.Columns.Count == 0)
            {
                dtItemCheckout.Columns.Add("ID", typeof(int)); // ItemID
                dtItemCheckout.Columns.Add("ItemName", typeof(string));
                dtItemCheckout.Columns.Add("StatusID", typeof(int));
                dtItemCheckout.Columns.Add("Status", typeof(string));
                dtItemCheckout.Columns.Add("Qty", typeof(int));
                dtItemCheckout.Columns.Add("Price", typeof(int));
                dtItemCheckout.Columns.Add("SubTotal", typeof(int));
                dgvItem.DataSource = dtItemCheckout;
            }
        }

        void fillComboRoom()
        {
            using (SqlConnection con = Koneksi.GetConnection())
            {
                con.Open();
                // Ambil kamar yang sudah check-in (tidak null) tapi record checkout-nya belum diproses final
                string query = @"SELECT rr.ID, r.RoomNumber 
                         FROM ReservationRoom rr 
                         JOIN Room r ON rr.RoomID = r.ID 
                         WHERE rr.CheckInDateTime IS NOT NULL";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);
                cmbRoomNumber.DataSource = dt;
                cmbRoomNumber.DisplayMember = "RoomNumber";
                cmbRoomNumber.ValueMember = "ID"; // Ini ReservationRoomID
            }
        }

        void fillComboItem()
        {
            using (SqlConnection con = Koneksi.GetConnection())
            {
                con.Open();
                DataTable dt = new DataTable();
                new SqlDataAdapter("SELECT ID, Name, CompensationFee FROM Item", con).Fill(dt);
                cmbItem.DataSource = dt;
                cmbItem.DisplayMember = "Name";
                cmbItem.ValueMember = "ID";
            }
        }

        void fillComboItemStatus()
        {
            using (SqlConnection con = Koneksi.GetConnection())
            {
                con.Open();
                DataTable dt = new DataTable();
                new SqlDataAdapter("SELECT ID, Name FROM ItemStatus", con).Fill(dt);
                cmbItemStatus.DataSource = dt;
                cmbItemStatus.DisplayMember = "Name";
                cmbItemStatus.ValueMember = "ID";
            }
        }

        private void cmbRoomNumber_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbRoomNumber.SelectedValue != null && int.TryParse(cmbRoomNumber.SelectedValue.ToString(), out int resRoomId))
            {
                loadFoodAndDrinks(resRoomId);
            }
        }

        void loadFoodAndDrinks(int resRoomId)
        {
            using (SqlConnection con = Koneksi.GetConnection())
            {
                con.Open();
                string query = @"SELECT fd.Name, fdc.Qty, fdc.TotalPrice 
                         FROM FDCheckOut fdc 
                         JOIN FoodsAndDrinks fd ON fdc.FDID = fd.ID 
                         WHERE fdc.ReservationRoomID = @id";
                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@id", resRoomId);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvFoodAndDrinks.DataSource = dt;

                calculateGrandTotal();
            }
        }

        private void cmbItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbItem.SelectedItem is DataRowView drv)
            {
                txtCompensationFee.Text = drv["CompensationFee"].ToString();
                updateItemSubTotal();
            }
        }

        void updateItemSubTotal()
        {
            if (int.TryParse(txtCompensationFee.Text, out int fee))
            {
                txtSubTotal.Text = (fee * (int)nudQuantity.Value).ToString();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            dtItemCheckout.Rows.Add(
            cmbItem.SelectedValue,
            cmbItem.Text,
            cmbItemStatus.SelectedValue,
            cmbItemStatus.Text,
            (int)nudQuantity.Value,
            int.Parse(txtCompensationFee.Text),
            int.Parse(txtSubTotal.Text)
            );
            calculateGrandTotal();
        }

        void calculateGrandTotal()
        {
            int totalItem = 0;
            int totalFD = 0;

            // Hitung denda barang
            foreach (DataRow row in dtItemCheckout.Rows)
                totalItem += Convert.ToInt32(row["SubTotal"]);

            // Hitung F&D dari dgv
            foreach (DataGridViewRow row in dgvFoodAndDrinks.Rows)
            {
                if (row.Cells["TotalPrice"].Value != null)
                    totalFD += Convert.ToInt32(row.Cells["TotalPrice"].Value);
            }

            lblTotalItem.Text = "Total Price: Rp. " + totalItem.ToString("N0");
            lblTotalFoodadnD.Text = "Total Price: Rp. " + totalFD.ToString("N0");
            lblTotalCharge.Text = "Total Charge: Rp. " + (totalItem + totalFD).ToString("N0");
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = Koneksi.GetConnection())
            {
                con.Open();
                SqlTransaction trans = con.BeginTransaction();
                try
                {
                    int resRoomId = (int)cmbRoomNumber.SelectedValue;

                    // 1. Simpan denda ke ReservationCheckOut
                    foreach (DataRow row in dtItemCheckout.Rows)
                    {
                        string q = @"INSERT INTO ReservationCheckOut (ReservationRoomID, ItemID, ItemStatusID, Qty, TotalCharge) 
                             VALUES (@rrID, @itemID, @statusID, @qty, @total)";
                        SqlCommand cmd = new SqlCommand(q, con, trans);
                        cmd.Parameters.AddWithValue("@rrID", resRoomId);
                        cmd.Parameters.AddWithValue("@itemID", row["ID"]);
                        cmd.Parameters.AddWithValue("@statusID", row["StatusID"]);
                        cmd.Parameters.AddWithValue("@qty", row["Qty"]);
                        cmd.Parameters.AddWithValue("@total", row["SubTotal"]);
                        cmd.ExecuteNonQuery();
                    }

                    // 2. Update status kamar (Selesai Menginap)
                    string updateQ = "UPDATE ReservationRoom SET CheckOutDateTime = GETDATE() WHERE ID = @id";
                    SqlCommand cmdUp = new SqlCommand(updateQ, con, trans);
                    cmdUp.Parameters.AddWithValue("@id", resRoomId);
                    cmdUp.ExecuteNonQuery();

                    trans.Commit();
                    MessageBox.Show("Check Out Berhasil!");
                    this.Close(); // Atau panggil ResetForm()
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    MessageBox.Show("Gagal Check Out: " + ex.Message);
                }
            }
        }
    }
}
