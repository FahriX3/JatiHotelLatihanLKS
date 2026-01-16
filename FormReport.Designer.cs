namespace JatiHotel
{
    partial class FormReport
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
            this.label2 = new System.Windows.Forms.Label();
            this.cbToday = new System.Windows.Forms.CheckBox();
            this.cbForm = new System.Windows.Forms.CheckBox();
            this.dtpToday = new System.Windows.Forms.DateTimePicker();
            this.dtpForm1 = new System.Windows.Forms.DateTimePicker();
            this.dtpFormTo = new System.Windows.Forms.DateTimePicker();
            this.btnPreview = new System.Windows.Forms.Button();
            this.dgvData = new System.Windows.Forms.DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.dgvData)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(26, 25);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(177, 13);
            this.label1.TabIndex = 0;
            this.label1.Text = "Choose One Option to Print Preview";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(376, 100);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(20, 13);
            this.label2.TabIndex = 1;
            this.label2.Text = "To";
            // 
            // cbToday
            // 
            this.cbToday.AutoSize = true;
            this.cbToday.Location = new System.Drawing.Point(55, 54);
            this.cbToday.Name = "cbToday";
            this.cbToday.Size = new System.Drawing.Size(102, 17);
            this.cbToday.TabIndex = 2;
            this.cbToday.Text = "Check In Today";
            this.cbToday.UseVisualStyleBackColor = true;
            this.cbToday.CheckedChanged += new System.EventHandler(this.cbToday_CheckedChanged);
            // 
            // cbForm
            // 
            this.cbForm.AutoSize = true;
            this.cbForm.Location = new System.Drawing.Point(55, 96);
            this.cbForm.Name = "cbForm";
            this.cbForm.Size = new System.Drawing.Size(95, 17);
            this.cbForm.TabIndex = 3;
            this.cbForm.Text = "Check In From";
            this.cbForm.UseVisualStyleBackColor = true;
            this.cbForm.CheckedChanged += new System.EventHandler(this.cbForm_CheckedChanged);
            // 
            // dtpToday
            // 
            this.dtpToday.Location = new System.Drawing.Point(165, 51);
            this.dtpToday.Name = "dtpToday";
            this.dtpToday.Size = new System.Drawing.Size(452, 20);
            this.dtpToday.TabIndex = 4;
            this.dtpToday.ValueChanged += new System.EventHandler(this.dtpToday_ValueChanged);
            // 
            // dtpForm1
            // 
            this.dtpForm1.Location = new System.Drawing.Point(165, 96);
            this.dtpForm1.Name = "dtpForm1";
            this.dtpForm1.Size = new System.Drawing.Size(200, 20);
            this.dtpForm1.TabIndex = 5;
            // 
            // dtpFormTo
            // 
            this.dtpFormTo.Location = new System.Drawing.Point(417, 96);
            this.dtpFormTo.Name = "dtpFormTo";
            this.dtpFormTo.Size = new System.Drawing.Size(200, 20);
            this.dtpFormTo.TabIndex = 6;
            // 
            // btnPreview
            // 
            this.btnPreview.Location = new System.Drawing.Point(290, 145);
            this.btnPreview.Name = "btnPreview";
            this.btnPreview.Size = new System.Drawing.Size(75, 23);
            this.btnPreview.TabIndex = 7;
            this.btnPreview.Text = "Preview";
            this.btnPreview.UseVisualStyleBackColor = true;
            this.btnPreview.Click += new System.EventHandler(this.btnPreview_Click);
            // 
            // dgvData
            // 
            this.dgvData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvData.Location = new System.Drawing.Point(12, 183);
            this.dgvData.Name = "dgvData";
            this.dgvData.Size = new System.Drawing.Size(605, 219);
            this.dgvData.TabIndex = 8;
            // 
            // FormReport
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(638, 414);
            this.Controls.Add(this.dgvData);
            this.Controls.Add(this.btnPreview);
            this.Controls.Add(this.dtpFormTo);
            this.Controls.Add(this.dtpForm1);
            this.Controls.Add(this.dtpToday);
            this.Controls.Add(this.cbForm);
            this.Controls.Add(this.cbToday);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Name = "FormReport";
            this.Text = "FormReport";
            this.Load += new System.EventHandler(this.FormReport_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvData)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.CheckBox cbToday;
        private System.Windows.Forms.CheckBox cbForm;
        private System.Windows.Forms.DateTimePicker dtpToday;
        private System.Windows.Forms.DateTimePicker dtpForm1;
        private System.Windows.Forms.DateTimePicker dtpFormTo;
        private System.Windows.Forms.Button btnPreview;
        private System.Windows.Forms.DataGridView dgvData;
    }
}