namespace DeviceTrackingManagementSystem
{
    partial class MaintenanceForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbDevices = new System.Windows.Forms.ComboBox();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.btnStartMaintenance = new System.Windows.Forms.Button();
            this.btnCompleteMaintenance = new System.Windows.Forms.Button();
            this.btnClose = new System.Windows.Forms.Button();
            this.dgvMaintenance = new System.Windows.Forms.DataGridView();
            this.label2 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvMaintenance)).BeginInit();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(22, 71);
            this.label1.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(217, 17);
            this.label1.TabIndex = 0;
            this.label1.Text = "Device Maintenance Management";
            // 
            // cmbDevices
            // 
            this.cmbDevices.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDevices.FormattingEnabled = true;
            this.cmbDevices.Location = new System.Drawing.Point(247, 71);
            this.cmbDevices.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.cmbDevices.Name = "cmbDevices";
            this.cmbDevices.Size = new System.Drawing.Size(160, 25);
            this.cmbDevices.TabIndex = 1;
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(36, 124);
            this.txtDescription.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(307, 79);
            this.txtDescription.TabIndex = 2;
            // 
            // btnStartMaintenance
            // 
            this.btnStartMaintenance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(46)))), ((int)(((byte)(134)))), ((int)(((byte)(193)))));
            this.btnStartMaintenance.FlatAppearance.BorderSize = 0;
            this.btnStartMaintenance.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnStartMaintenance.ForeColor = System.Drawing.Color.White;
            this.btnStartMaintenance.Location = new System.Drawing.Point(449, 71);
            this.btnStartMaintenance.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnStartMaintenance.Name = "btnStartMaintenance";
            this.btnStartMaintenance.Size = new System.Drawing.Size(168, 30);
            this.btnStartMaintenance.TabIndex = 3;
            this.btnStartMaintenance.Text = "Start Maintenance";
            this.btnStartMaintenance.UseVisualStyleBackColor = false;
            this.btnStartMaintenance.Click += new System.EventHandler(this.btnStartMaintenance_Click);
            // 
            // btnCompleteMaintenance
            // 
            this.btnCompleteMaintenance.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(174)))), ((int)(((byte)(96)))));
            this.btnCompleteMaintenance.FlatAppearance.BorderSize = 0;
            this.btnCompleteMaintenance.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnCompleteMaintenance.ForeColor = System.Drawing.Color.White;
            this.btnCompleteMaintenance.Location = new System.Drawing.Point(449, 124);
            this.btnCompleteMaintenance.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnCompleteMaintenance.Name = "btnCompleteMaintenance";
            this.btnCompleteMaintenance.Size = new System.Drawing.Size(168, 30);
            this.btnCompleteMaintenance.TabIndex = 4;
            this.btnCompleteMaintenance.Text = "Complete Maintenance";
            this.btnCompleteMaintenance.UseVisualStyleBackColor = false;
            this.btnCompleteMaintenance.Click += new System.EventHandler(this.btnCompleteMaintenance_Click);
            // 
            // btnClose
            // 
            this.btnClose.BackColor = System.Drawing.Color.Gray;
            this.btnClose.FlatAppearance.BorderSize = 0;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.ForeColor = System.Drawing.Color.White;
            this.btnClose.Location = new System.Drawing.Point(483, 162);
            this.btnClose.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(100, 30);
            this.btnClose.TabIndex = 5;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // dgvMaintenance
            // 
            this.dgvMaintenance.AllowUserToAddRows = false;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(248)))));
            this.dgvMaintenance.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvMaintenance.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvMaintenance.BackgroundColor = System.Drawing.Color.White;
            this.dgvMaintenance.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvMaintenance.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvMaintenance.Location = new System.Drawing.Point(56, 229);
            this.dgvMaintenance.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.dgvMaintenance.Name = "dgvMaintenance";
            this.dgvMaintenance.ReadOnly = true;
            this.dgvMaintenance.RowHeadersVisible = false;
            this.dgvMaintenance.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvMaintenance.Size = new System.Drawing.Size(625, 243);
            this.dgvMaintenance.TabIndex = 6;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(58)))), ((int)(((byte)(95)))));
            this.label2.Location = new System.Drawing.Point(226, 9);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(292, 25);
            this.label2.TabIndex = 7;
            this.label2.Text = "MAINTENANCE MANAGEMENT";
            // 
            // MaintenanceForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(244)))), ((int)(((byte)(246)))), ((int)(((byte)(248)))));
            this.ClientSize = new System.Drawing.Size(924, 636);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.dgvMaintenance);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnCompleteMaintenance);
            this.Controls.Add(this.btnStartMaintenance);
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.cmbDevices);
            this.Controls.Add(this.label1);
            this.Font = new System.Drawing.Font("Segoe UI", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.Margin = new System.Windows.Forms.Padding(4, 4, 4, 4);
            this.MaximizeBox = false;
            this.Name = "MaintenanceForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "MaintenanceForm";
            this.Load += new System.EventHandler(this.MaintenanceForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvMaintenance)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.ComboBox cmbDevices;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Button btnStartMaintenance;
        private System.Windows.Forms.Button btnCompleteMaintenance;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.DataGridView dgvMaintenance;
        private System.Windows.Forms.Label label2;
    }
}