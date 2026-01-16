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
using static System.Net.Mime.MediaTypeNames;

namespace JatiHotel
{
    public partial class FormReservation : Form
    {
        int idcus;
        public FormReservation()
        {
            InitializeComponent();
        }

        private void FormReservation_Load(object sender, EventArgs e)
        {
            panelSearch.Visible = false;
            cbAddadd.Checked = true;
            SetupTable(); 
            fillComboRoomtype();
            fillComboItem();
            getDataCus();

            dtpCheckIn.Value = DateTime.Now;
            txtStaying.Text = "1";
            dtpCheckOut.Value = DateTime.Now.AddDays(1);

        }

        DataTable dtSelectedRooms = new DataTable();
        DataTable dtAddedItems = new DataTable();

        void SetupTable()
        {
            if (dtSelectedRooms.Columns.Count == 0)
            {
                dtSelectedRooms.Columns.Add("ID", typeof(int));
                dtSelectedRooms.Columns.Add("RoomNumber", typeof(string));
                dtSelectedRooms.Columns.Add("RoomFloor", typeof(string));
                dtSelectedRooms.Columns.Add("Price", typeof(int));
                dgvSelectedRoom.DataSource = dtSelectedRooms;
            }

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

        void loadAvailableRooms()
        {
            using (SqlConnection con = Koneksi.GetConnection())
            {
                con.Open();
                string query = @"
            SELECT r.ID, r.RoomNumber, r.RoomFloor, rt.RoomPrice 
            FROM Room r
            JOIN RoomType rt ON r.RoomTypeID = rt.ID
            WHERE r.RoomTypeID = @roomTypeID
            AND r.ID NOT IN (
                SELECT RoomID FROM ReservationRoom 
                WHERE NOT (CheckOutDateTime <= @checkIn OR CheckInDateTime >= @checkOut)
            )";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@roomTypeID", cmbRoomType.SelectedValue);
                cmd.Parameters.AddWithValue("@checkIn", dtpCheckIn.Value.Date);
                cmd.Parameters.AddWithValue("@checkOut", dtpCheckOut.Value.Date);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvAvailableRoom.DataSource = dt;
            }
        }

        void fillComboRoomtype()
        {
            using (SqlConnection con = Koneksi.GetConnection())
            {
                con.Open();
                SqlCommand cmd = new SqlCommand("SELECT ID, Name FROM RoomType", con);
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbRoomType.DataSource = dt;
                cmbRoomType.DisplayMember = "Name";
                cmbRoomType.ValueMember = "ID";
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

        void getDataCus(string txt = "")
        {
            using (SqlConnection con = Koneksi.GetConnection())
            {
                string query = "SELECT * FROM Customer WHERE Name LIKE @search OR Email LIKE @search";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@search", "%" + txt + "%");

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvDataSearch.DataSource = dt;
            }
        }

        private void cbSearchadd_CheckedChanged(object sender, EventArgs e)
        {
            if (cbAddadd.Checked)
            {
                cbAddadd.Checked = false;
                cbSearchs.Checked = true;
                cbAddS.Checked = false;
            }

            panelSearch.Visible = true;

        }


        private void cbAddS_CheckedChanged_1(object sender, EventArgs e)
        {
            if (cbSearchs.Checked)
            {
                cbSearchs.Checked = false;
                cbAddadd.Checked = true;
                cbSearchadd.Checked = false;
            }

            panelSearch.Visible = false;
        }

        private void dgvDataSearch_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                idcus = Convert.ToInt32(dgvDataSearch.Rows[e.RowIndex].Cells[0].Value);
            }
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            getDataCus(txtSearch.Text);
        }

        private void btnSearchReservation_Click(object sender, EventArgs e)
        {
            using (SqlConnection con = Koneksi.GetConnection())
            {
                string query = @"
        SELECT 
            r.ID, 
            r.RoomNumber, 
            r.RoomFloor, 
            rt.RoomPrice AS Price  -- Kita beri nama alias 'Price' di sini
        FROM Room r
        JOIN RoomType rt ON r.RoomTypeID = rt.ID
        WHERE r.RoomTypeID = @search";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@search", cmbRoomType.SelectedValue);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);
                dgvAvailableRoom.DataSource = dt;
            }
        }

        private void btnKanan_Click(object sender, EventArgs e)
        {
            if (dgvAvailableRoom.CurrentRow != null)
            {
                DataRowView drv = (DataRowView)dgvAvailableRoom.CurrentRow.DataBoundItem;
                DataRow rowToMove = drv.Row;

                dtSelectedRooms.ImportRow(rowToMove);

                rowToMove.Delete();

                calculateTotal();
            }
        }

        private void btnKiri_Click(object sender, EventArgs e)
        {
            if (dgvSelectedRoom.CurrentRow != null)
            {
                DataRowView drv = (DataRowView)dgvSelectedRoom.CurrentRow.DataBoundItem;

                dtSelectedRooms.Rows.Remove(drv.Row);

                loadAvailableRooms();

                calculateTotal();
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

        void calculateTotal()
        {
            long totalKamar = 0;
            long totalItem = 0;

            TimeSpan duration = dtpCheckOut.Value.Date - dtpCheckIn.Value.Date;
            int nights = duration.Days <= 0 ? 0 : duration.Days;

            foreach (DataRow row in dtSelectedRooms.Rows)
            {
                totalKamar += Convert.ToInt32(row["Price"]) * nights;
            }

            foreach (DataRow row in dtAddedItems.Rows)
            {
                totalItem += Convert.ToInt32(row["SubTotal"]);
            }

            lblTotalHarga.Text = "Total Price Rp. " + (totalKamar + totalItem).ToString("N0");
        }

        private void txtStaying_TextChanged(object sender, EventArgs e)
        {
            if (int.TryParse(txtStaying.Text, out int duration))
            {
                dtpCheckOut.Value = dtpCheckIn.Value.AddDays(duration);

                calculateTotal();

                loadAvailableRooms();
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

        private void nmQty_ValueChanged(object sender, EventArgs e)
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

        private string GenerateBookingCode()
        {
            string chars = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";
            Random random = new Random();
            return new string(Enumerable.Repeat(chars, 6)
              .Select(s => s[random.Next(s.Length)]).ToArray());
        }

        private void btnSubmit_Click(object sender, EventArgs e)
        {
            if (idcus == 0) { MessageBox.Show("Pilih Customer terlebih dahulu!"); return; }
            if (dtSelectedRooms.Rows.Count == 0) { MessageBox.Show("Pilih minimal 1 kamar!"); return; }

            using (SqlConnection con = Koneksi.GetConnection())
            {
                con.Open();
                SqlTransaction transaction = con.BeginTransaction();

                try
                {
                    string queryRes = @"INSERT INTO Reservation (DateTime, EmployeeID, CustomerID, BookingCode) 
                                OUTPUT INSERTED.ID 
                                VALUES (GETDATE(), @empId, @cusId, @code)";

                    SqlCommand cmdRes = new SqlCommand(queryRes, con, transaction);
                    cmdRes.Parameters.AddWithValue("@empId", 1);
                    cmdRes.Parameters.AddWithValue("@cusId", idcus);
                    cmdRes.Parameters.AddWithValue("@code", GenerateBookingCode());

                    int reservationId = (int)cmdRes.ExecuteScalar();

                    foreach (DataRow roomRow in dtSelectedRooms.Rows)
                    {
                        string queryRoom = @"INSERT INTO ReservationRoom 
                                    (ReservationID, RoomID, StartDateTime, DurationNights, RoomPrice, CheckInDateTime, CheckOutDateTime)
                                    OUTPUT INSERTED.ID
                                    VALUES (@resId, @roomId, @start, @duration, @price, @checkIn, @checkOut)";

                        SqlCommand cmdRoom = new SqlCommand(queryRoom, con, transaction);
                        cmdRoom.Parameters.AddWithValue("@resId", reservationId);
                        cmdRoom.Parameters.AddWithValue("@roomId", roomRow["ID"]);
                        cmdRoom.Parameters.AddWithValue("@start", dtpCheckIn.Value.Date);
                        cmdRoom.Parameters.AddWithValue("@duration", int.Parse(txtStaying.Text));
                        cmdRoom.Parameters.AddWithValue("@price", roomRow["Price"]);
                        cmdRoom.Parameters.AddWithValue("@checkIn", dtpCheckIn.Value);
                        cmdRoom.Parameters.AddWithValue("@checkOut", dtpCheckOut.Value);

                        int resRoomId = (int)cmdRoom.ExecuteScalar();

                        foreach (DataRow itemRow in dtAddedItems.Rows)
                        {
                            string queryItem = @"INSERT INTO ReservationRequestItem (ReservationRoomID, ItemID, Qty, TotalPrice)
                                        VALUES (@resRoomId, @itemId, @qty, @total)";

                            SqlCommand cmdItem = new SqlCommand(queryItem, con, transaction);
                            cmdItem.Parameters.AddWithValue("@resRoomId", resRoomId);
                            cmdItem.Parameters.AddWithValue("@itemId", itemRow["ID"]);
                            cmdItem.Parameters.AddWithValue("@qty", itemRow["Qty"]);
                            cmdItem.Parameters.AddWithValue("@total", itemRow["SubTotal"]);
                            cmdItem.ExecuteNonQuery();
                        }
                    }

                    transaction.Commit();
                    MessageBox.Show("Reservasi Berhasil Disimpan!", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    ResetForm();
                }
                catch (Exception ex)
                {
                    transaction.Rollback();
                    MessageBox.Show("Terjadi Kesalahan: " + ex.Message);
                }
            }

            void ResetForm()
            {
                idcus = 0;
                txtSearch.Clear();
                getDataCus();

                dtpCheckIn.Value = DateTime.Now;
                txtStaying.Text = "1";
                dtpCheckOut.Value = DateTime.Now.AddDays(1);

                dtSelectedRooms.Rows.Clear();
                dtAddedItems.Rows.Clear();

                nmQty.Value = 1;
                if (cmbItem.Items.Count > 0) cmbItem.SelectedIndex = 0;

                calculateTotal();

                loadAvailableRooms();
            }
        }

        private void txtItemPrice_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
