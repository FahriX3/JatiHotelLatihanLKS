using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace JatiHotel
{
    public partial class FormMain : Form
    {
        public FormMain()
        {
            InitializeComponent();
        }

        private void btnMaterRoomType_Click(object sender, EventArgs e)
        {
            FormMasterRoomType mstRoomType = new FormMasterRoomType();
            mstRoomType.ShowDialog();
        }

        private void btnMasterRoom_Click(object sender, EventArgs e)
        {
            FormMasterRoom msRomm = new FormMasterRoom();
            msRomm.ShowDialog();
        }

        private void btnMasterEmploye_Click(object sender, EventArgs e)
        {
            FormMasterEmployee msEmploye = new FormMasterEmployee();
            msEmploye.ShowDialog();
        }

        private void btnMasterItem_Click(object sender, EventArgs e)
        {
            FormMasterItem msItem = new FormMasterItem();
            msItem.ShowDialog();
        }

        private void btnFood_Click(object sender, EventArgs e)
        {
            FormMasterFoodAndDrink msFood = new FormMasterFoodAndDrink();
            msFood.ShowDialog();
        }

        private void btnCheckIn_Click(object sender, EventArgs e)
        {
            FormCheckIn fcin = new FormCheckIn();
            fcin.ShowDialog();
        }

        private void btnCheckOut_Click(object sender, EventArgs e)
        {
            FormCheckOut fco = new FormCheckOut();
            fco.ShowDialog();
        }

        private void btnReservation_Click(object sender, EventArgs e)
        {
            FormReservation frs = new FormReservation();
            frs.ShowDialog();
        }

        private void btnRequest_Click(object sender, EventArgs e)
        {
            FormRequestAdditionalItem fradt = new FormRequestAdditionalItem();
            fradt.ShowDialog();
        }

        private void btnReport_Click(object sender, EventArgs e)
        {
            FormReport frp = new FormReport();
            frp.ShowDialog();
        }

        private void btnReportChart_Click(object sender, EventArgs e)
        {
            FormReportInChartForm frpch = new FormReportInChartForm();
            frpch.ShowDialog();
        }
    }
}
