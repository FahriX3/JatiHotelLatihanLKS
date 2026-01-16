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
    public partial class FormReportInChartForm : Form
    {
        public FormReportInChartForm()
        {
            InitializeComponent();
        }

        private void FormReportInChartForm_Load(object sender, EventArgs e)
        {
            fillComboYear();

            if (cmbYear.Items.Count > 0)
            {
                btnPreview_Click(null, null);
            }
        }

        void fillComboYear()
        {
            using (SqlConnection con = Koneksi.GetConnection())
            {
                con.Open();
                string query = "SELECT DISTINCT YEAR(StartDateTime) as Year FROM ReservationRoom ORDER BY Year DESC";
                SqlDataAdapter da = new SqlDataAdapter(query, con);
                DataTable dt = new DataTable();
                da.Fill(dt);

                cmbYear.DataSource = dt;
                cmbYear.DisplayMember = "Year";
                cmbYear.ValueMember = "Year";
            }
        }

        private void btnPreview_Click(object sender, EventArgs e)
        {
            if (cmbYear.SelectedValue == null) return;

            using (SqlConnection con = Koneksi.GetConnection())
            {
                con.Open();
                string query = @"SELECT MONTH(StartDateTime) as MonthNum, COUNT(ID) as TotalGuest 
                         FROM ReservationRoom 
                         WHERE YEAR(StartDateTime) = @year 
                         GROUP BY MONTH(StartDateTime) 
                         ORDER BY MonthNum ASC";

                SqlCommand cmd = new SqlCommand(query, con);
                cmd.Parameters.AddWithValue("@year", cmbYear.SelectedValue);

                SqlDataAdapter da = new SqlDataAdapter(cmd);
                DataTable dt = new DataTable();
                da.Fill(dt);

                chartData.Series.Clear();
                chartData.Titles.Clear();

                chartData.Titles.Add("Number of Guests in " + cmbYear.SelectedValue.ToString());
                var series = chartData.Series.Add("Guests");
                series.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Column;

                string[] monthNames = { "", "Jan", "Feb", "Mar", "Apr", "May", "Jun", "Jul", "Aug", "Sep", "Oct", "Nov", "Dec" };

                foreach (DataRow row in dt.Rows)
                {
                    int monthIdx = Convert.ToInt32(row["MonthNum"]);
                    series.Points.AddXY(monthNames[monthIdx], row["TotalGuest"]);
                }

                series.IsValueShownAsLabel = true;
            }
        }

        private void chartData_Click(object sender, EventArgs e)
        {

        }
    }
}
