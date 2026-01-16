namespace JatiHotel
{
    partial class FormMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.label1 = new System.Windows.Forms.Label();
            this.btnCheckIn = new System.Windows.Forms.Button();
            this.btnCheckOut = new System.Windows.Forms.Button();
            this.btnMaterRoomType = new System.Windows.Forms.Button();
            this.btnMasterRoom = new System.Windows.Forms.Button();
            this.btnMasterEmploye = new System.Windows.Forms.Button();
            this.btnMasterItem = new System.Windows.Forms.Button();
            this.btnFood = new System.Windows.Forms.Button();
            this.btnReservation = new System.Windows.Forms.Button();
            this.btnRequest = new System.Windows.Forms.Button();
            this.btnReport = new System.Windows.Forms.Button();
            this.btnReportChart = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 15.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(350, 23);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(123, 25);
            this.label1.TabIndex = 0;
            this.label1.Text = "Form Main";
            // 
            // btnCheckIn
            // 
            this.btnCheckIn.Location = new System.Drawing.Point(29, 147);
            this.btnCheckIn.Name = "btnCheckIn";
            this.btnCheckIn.Size = new System.Drawing.Size(138, 143);
            this.btnCheckIn.TabIndex = 1;
            this.btnCheckIn.Text = "Check In";
            this.btnCheckIn.UseVisualStyleBackColor = true;
            this.btnCheckIn.Click += new System.EventHandler(this.btnCheckIn_Click);
            // 
            // btnCheckOut
            // 
            this.btnCheckOut.Location = new System.Drawing.Point(216, 147);
            this.btnCheckOut.Name = "btnCheckOut";
            this.btnCheckOut.Size = new System.Drawing.Size(135, 143);
            this.btnCheckOut.TabIndex = 2;
            this.btnCheckOut.Text = "Check Out";
            this.btnCheckOut.UseVisualStyleBackColor = true;
            this.btnCheckOut.Click += new System.EventHandler(this.btnCheckOut_Click);
            // 
            // btnMaterRoomType
            // 
            this.btnMaterRoomType.Location = new System.Drawing.Point(59, 71);
            this.btnMaterRoomType.Name = "btnMaterRoomType";
            this.btnMaterRoomType.Size = new System.Drawing.Size(129, 23);
            this.btnMaterRoomType.TabIndex = 3;
            this.btnMaterRoomType.Text = "Master Romm Type";
            this.btnMaterRoomType.UseVisualStyleBackColor = true;
            this.btnMaterRoomType.Click += new System.EventHandler(this.btnMaterRoomType_Click);
            // 
            // btnMasterRoom
            // 
            this.btnMasterRoom.Location = new System.Drawing.Point(194, 71);
            this.btnMasterRoom.Name = "btnMasterRoom";
            this.btnMasterRoom.Size = new System.Drawing.Size(129, 23);
            this.btnMasterRoom.TabIndex = 4;
            this.btnMasterRoom.Text = "Master Romm";
            this.btnMasterRoom.UseVisualStyleBackColor = true;
            this.btnMasterRoom.Click += new System.EventHandler(this.btnMasterRoom_Click);
            // 
            // btnMasterEmploye
            // 
            this.btnMasterEmploye.Location = new System.Drawing.Point(329, 71);
            this.btnMasterEmploye.Name = "btnMasterEmploye";
            this.btnMasterEmploye.Size = new System.Drawing.Size(129, 23);
            this.btnMasterEmploye.TabIndex = 5;
            this.btnMasterEmploye.Text = "Master Employee";
            this.btnMasterEmploye.UseVisualStyleBackColor = true;
            this.btnMasterEmploye.Click += new System.EventHandler(this.btnMasterEmploye_Click);
            // 
            // btnMasterItem
            // 
            this.btnMasterItem.Location = new System.Drawing.Point(464, 71);
            this.btnMasterItem.Name = "btnMasterItem";
            this.btnMasterItem.Size = new System.Drawing.Size(129, 23);
            this.btnMasterItem.TabIndex = 6;
            this.btnMasterItem.Text = "Master Item";
            this.btnMasterItem.UseVisualStyleBackColor = true;
            this.btnMasterItem.Click += new System.EventHandler(this.btnMasterItem_Click);
            // 
            // btnFood
            // 
            this.btnFood.Location = new System.Drawing.Point(599, 71);
            this.btnFood.Name = "btnFood";
            this.btnFood.Size = new System.Drawing.Size(129, 23);
            this.btnFood.TabIndex = 7;
            this.btnFood.Text = "Master Food and Drink";
            this.btnFood.UseVisualStyleBackColor = true;
            this.btnFood.Click += new System.EventHandler(this.btnFood_Click);
            // 
            // btnReservation
            // 
            this.btnReservation.Location = new System.Drawing.Point(397, 147);
            this.btnReservation.Name = "btnReservation";
            this.btnReservation.Size = new System.Drawing.Size(135, 143);
            this.btnReservation.TabIndex = 8;
            this.btnReservation.Text = "Reservation";
            this.btnReservation.UseVisualStyleBackColor = true;
            this.btnReservation.Click += new System.EventHandler(this.btnReservation_Click);
            // 
            // btnRequest
            // 
            this.btnRequest.Location = new System.Drawing.Point(587, 147);
            this.btnRequest.Name = "btnRequest";
            this.btnRequest.Size = new System.Drawing.Size(159, 143);
            this.btnRequest.TabIndex = 9;
            this.btnRequest.Text = "Request Additional Item";
            this.btnRequest.UseVisualStyleBackColor = true;
            this.btnRequest.Click += new System.EventHandler(this.btnRequest_Click);
            // 
            // btnReport
            // 
            this.btnReport.Location = new System.Drawing.Point(29, 358);
            this.btnReport.Name = "btnReport";
            this.btnReport.Size = new System.Drawing.Size(159, 23);
            this.btnReport.TabIndex = 10;
            this.btnReport.Text = "Report Form";
            this.btnReport.UseVisualStyleBackColor = true;
            this.btnReport.Click += new System.EventHandler(this.btnReport_Click);
            // 
            // btnReportChart
            // 
            this.btnReportChart.Location = new System.Drawing.Point(206, 358);
            this.btnReportChart.Name = "btnReportChart";
            this.btnReportChart.Size = new System.Drawing.Size(159, 23);
            this.btnReportChart.TabIndex = 11;
            this.btnReportChart.Text = "Report in Chart Form";
            this.btnReportChart.UseVisualStyleBackColor = true;
            this.btnReportChart.Click += new System.EventHandler(this.btnReportChart_Click);
            // 
            // FormMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnReportChart);
            this.Controls.Add(this.btnReport);
            this.Controls.Add(this.btnRequest);
            this.Controls.Add(this.btnReservation);
            this.Controls.Add(this.btnFood);
            this.Controls.Add(this.btnMasterItem);
            this.Controls.Add(this.btnMasterEmploye);
            this.Controls.Add(this.btnMasterRoom);
            this.Controls.Add(this.btnMaterRoomType);
            this.Controls.Add(this.btnCheckOut);
            this.Controls.Add(this.btnCheckIn);
            this.Controls.Add(this.label1);
            this.Name = "FormMain";
            this.Text = "FormMain";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnCheckIn;
        private System.Windows.Forms.Button btnCheckOut;
        private System.Windows.Forms.Button btnMaterRoomType;
        private System.Windows.Forms.Button btnMasterRoom;
        private System.Windows.Forms.Button btnMasterEmploye;
        private System.Windows.Forms.Button btnMasterItem;
        private System.Windows.Forms.Button btnFood;
        private System.Windows.Forms.Button btnReservation;
        private System.Windows.Forms.Button btnRequest;
        private System.Windows.Forms.Button btnReport;
        private System.Windows.Forms.Button btnReportChart;
    }
}