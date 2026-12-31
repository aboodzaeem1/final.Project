namespace WindowsFormsApp3.Forms
{
    partial class RatesForm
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
            this.LbLTitle = new System.Windows.Forms.Label();
            this.LbLDate = new System.Windows.Forms.Label();
            this.cmbDates = new System.Windows.Forms.ComboBox();
            this.btnImport = new System.Windows.Forms.Button();
            this.dgvRates = new System.Windows.Forms.DataGridView();
            this.colCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblInfo = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvRates)).BeginInit();
            this.SuspendLayout();
            // 
            // LbLTitle
            // 
            this.LbLTitle.AutoSize = true;
            this.LbLTitle.Font = new System.Drawing.Font("Tahoma", 13F);
            this.LbLTitle.Location = new System.Drawing.Point(18, 24);
            this.LbLTitle.Name = "LbLTitle";
            this.LbLTitle.Size = new System.Drawing.Size(193, 27);
            this.LbLTitle.TabIndex = 0;
            this.LbLTitle.Text = "اسعار صرف العملات";
            // 
            // LbLDate
            // 
            this.LbLDate.AutoSize = true;
            this.LbLDate.Font = new System.Drawing.Font("Ebrima", 10F);
            this.LbLDate.Location = new System.Drawing.Point(20, 88);
            this.LbLDate.Name = "LbLDate";
            this.LbLDate.Size = new System.Drawing.Size(47, 23);
            this.LbLDate.TabIndex = 1;
            this.LbLDate.Text = "التاريخ";
            // 
            // cmbDates
            // 
            this.cmbDates.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbDates.FormattingEnabled = true;
            this.cmbDates.Location = new System.Drawing.Point(130, 89);
            this.cmbDates.Name = "cmbDates";
            this.cmbDates.Size = new System.Drawing.Size(145, 24);
            this.cmbDates.TabIndex = 2;
            // 
            // btnImport
            // 
            this.btnImport.BackColor = System.Drawing.SystemColors.MenuHighlight;
            this.btnImport.Font = new System.Drawing.Font("Tahoma", 10F);
            this.btnImport.ForeColor = System.Drawing.Color.White;
            this.btnImport.Location = new System.Drawing.Point(582, 58);
            this.btnImport.Name = "btnImport";
            this.btnImport.Size = new System.Drawing.Size(150, 35);
            this.btnImport.TabIndex = 3;
            this.btnImport.Text = "استيراد";
            this.btnImport.UseVisualStyleBackColor = false;
            // 
            // dgvRates
            // 
            this.dgvRates.AllowUserToAddRows = false;
            this.dgvRates.AllowUserToDeleteRows = false;
            this.dgvRates.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvRates.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRates.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colCode,
            this.colName,
            this.colRate});
            this.dgvRates.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.dgvRates.Location = new System.Drawing.Point(0, 218);
            this.dgvRates.Name = "dgvRates";
            this.dgvRates.ReadOnly = true;
            this.dgvRates.RowTemplate.Height = 26;
            this.dgvRates.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRates.Size = new System.Drawing.Size(746, 307);
            this.dgvRates.TabIndex = 4;
            // 
            // colCode
            // 
            this.colCode.DataPropertyName = "Code";
            this.colCode.HeaderText = "الرمز";
            this.colCode.Name = "colCode";
            this.colCode.ReadOnly = true;
            // 
            // colName
            // 
            this.colName.DataPropertyName = "Name";
            this.colName.HeaderText = "العملة";
            this.colName.Name = "colName";
            this.colName.ReadOnly = true;
            // 
            // colRate
            // 
            this.colRate.DataPropertyName = "PerDollar";
            this.colRate.HeaderText = "لكل دولار";
            this.colRate.Name = "colRate";
            this.colRate.ReadOnly = true;
            // 
            // lblInfo
            // 
            this.lblInfo.AutoSize = true;
            this.lblInfo.Font = new System.Drawing.Font("Tahoma", 10F);
            this.lblInfo.Location = new System.Drawing.Point(22, 184);
            this.lblInfo.Name = "lblInfo";
            this.lblInfo.Size = new System.Drawing.Size(200, 21);
            this.lblInfo.TabIndex = 5;
            this.lblInfo.Text = "عدد العملات و تاريخ البيانات";
            // 
            // RatesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(746, 525);
            this.Controls.Add(this.lblInfo);
            this.Controls.Add(this.dgvRates);
            this.Controls.Add(this.btnImport);
            this.Controls.Add(this.cmbDates);
            this.Controls.Add(this.LbLDate);
            this.Controls.Add(this.LbLTitle);
            this.Name = "RatesForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Text = "RatesForm";
            ((System.ComponentModel.ISupportInitialize)(this.dgvRates)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label LbLTitle;
        private System.Windows.Forms.Label LbLDate;
        private System.Windows.Forms.ComboBox cmbDates;
        private System.Windows.Forms.Button btnImport;
        private System.Windows.Forms.DataGridView dgvRates;
        private System.Windows.Forms.Label lblInfo;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRate;
    }
}