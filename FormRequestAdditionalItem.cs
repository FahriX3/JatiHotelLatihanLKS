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
    public partial class FormRequestAdditionalItem : Form
    {
        public FormRequestAdditionalItem()
        {
            InitializeComponent();
        }

        void fillComboRoom()
        {
            using (SqlConnection con = Koneksi.GetConnection())
            {
                con.Open();
                string query = @"SELECT rr.ID, r.RoomNumber 
                         FROM ReservationRoom rr 
                         JOIN Room r ON rr.RoomID = r.ID 
                         WHERE rr.CheckOutDateTime >= GETDATE()";

                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbRoomNumber.DataSource = dt;
                cmbRoomNumber.DisplayMember = "RoomNumber";
                cmbRoomNumber.ValueMember = "ID";
            }
        }

        void fillComboItem()
        {
            using (SqlConnection con = Koneksi.GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT ID, Name, RequestPrice FROM Item", con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbItem.DataSource = dt;
                cmbItem.DisplayMember = "Name";
                cmbItem.ValueMember = "ID";

                if (dt.Rows.Count > 0)
                {
                    txtItemPrice.Text = dt.Rows[0]["RequestPrice"].ToString();
                    updateSubTotal();
                }
            }
        }

        DataTable dtAddedItems = new DataTable();
        void SetupTable()
        {

            if (dtAddedItems.Columns.Count == 0)
            {
                dtAddedItems.Columns.Add("ID", typeof(int));
                dtAddedItems.Columns.Add("Name", typeof(string));
                dtAddedItems.Columns.Add("Price", typeof(int));
                dtAddedItems.Columns.Add("Qty", typeof(int));
                dtAddedItems.Columns.Add("SubTotal", typeof(int));
                dgvAdditionalItem.DataSource = dtAddedItems;
            }
        }

        private void cmbItem_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbItem.SelectedValue != null && cmbItem.SelectedItem is DataRowView drv)
            {
                txtItemPrice.Text = drv["RequestPrice"].ToString();
                updateSubTotal();
            }
        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {
            updateSubTotal();
        }

        void updateSubTotal()
        {
            if (int.TryParse(txtItemPrice.Text, out int price))
            {
                int qty = (int)nmQty.Value;
                txtSubTotal.Text = (price * qty).ToString();
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (cmbItem.SelectedValue == null) return;

            int itemId = (int)cmbItem.SelectedValue;
            string itemName = cmbItem.Text;
            int price = int.Parse(txtItemPrice.Text);
            int qty = (int)nmQty.Value;
            int subTotal = int.Parse(txtSubTotal.Text);

            DataRow existingRow = dtAddedItems.AsEnumerable()
                .FirstOrDefault(r => r.Field<int>("ID") == itemId);

            if (existingRow != null)
            {
                existingRow["Qty"] = (int)existingRow["Qty"] + qty;
                existingRow["SubTotal"] = (int)existingRow["Qty"] * price;
            }
            else
            {
                dtAddedItems.Rows.Add(itemId, itemName, price, qty, subTotal);
            }

            calculateTotal();
        }

        private void FormRequestAdditionalItem_Load(object sender, EventArgs e)
        {
            SetupTable();
            SetupTable();
            fillComboRoom();
            fillComboItem();
        }

        void calculateTotal()
        {
            long totalKamar = 0;
            long totalItem = 0;

            

            foreach (DataRow row in dtAddedItems.Rows)
            {
                totalItem += Convert.ToInt32(row["SubTotal"]);
            }

            lblTotalHarga.Text = "Total Price Rp. " + (totalItem).ToString("N0");
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (cmbRoomNumber.SelectedValue == null) { MessageBox.Show("Pilih Kamar dulu!"); return; }
            if (dtAddedItems.Rows.Count == 0) { MessageBox.Show("Tambah item dulu ke list!"); return; }

            using (SqlConnection con = Koneksi.GetConnection())
            {
                con.Open();
                SqlTransaction trans = con.BeginTransaction();

                try
                {
                    foreach (DataRow row in dtAddedItems.Rows)
                    {
                        string query = @"INSERT INTO ReservationRequestItem (ReservationRoomID, ItemID, Qty, TotalPrice) 
                                 VALUES (@rrID, @itemID, @qty, @total)";

                        SqlCommand cmd = new SqlCommand(query, con, trans);
                        cmd.Parameters.AddWithValue("@rrID", cmbRoomNumber.SelectedValue); // ID dari ReservationRoom
                        cmd.Parameters.AddWithValue("@itemID", row["ID"]);
                        cmd.Parameters.AddWithValue("@qty", row["Qty"]);
                        cmd.Parameters.AddWithValue("@total", row["SubTotal"]);
                        cmd.ExecuteNonQuery();
                    }

                    trans.Commit();
                    MessageBox.Show("Request Additional Item Berhasil disimpan!");
                    ResetForm();
                }
                catch (Exception ex)
                {
                    trans.Rollback();
                    MessageBox.Show("Error: " + ex.Message);
                }
            }
        }

        void ResetForm()
        {
            dtAddedItems.Rows.Clear();
            nmQty.Value = 0;
            txtSubTotal.Clear();
            lblTotalHarga.Text = "Total Price: Rp. 0";
            if (cmbRoomNumber.Items.Count > 0) cmbRoomNumber.SelectedIndex = 0;
            if (cmbItem.Items.Count > 0) cmbItem.SelectedIndex = 0;
        }
    }
}
