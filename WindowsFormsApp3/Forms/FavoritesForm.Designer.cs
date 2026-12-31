using System;

namespace WindowsFormsApp3.Forms
{
    partial class FavoritesForm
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
            this.lblTile = new System.Windows.Forms.Label();
            this.btnUse = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.lblHint = new System.Windows.Forms.Label();
            this.dgvFav = new System.Windows.Forms.DataGridView();
            this.colFrom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colTo = new System.Windows.Forms.DataGridViewTextBoxColumn();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFav)).BeginInit();
            this.SuspendLayout();
            // 
            // lblTile
            // 
            this.lblTile.AutoSize = true;
            this.lblTile.Font = new System.Drawing.Font("Tahoma", 12F);
            this.lblTile.Location = new System.Drawing.Point(36, 18);
            this.lblTile.Name = "lblTile";
            this.lblTile.Size = new System.Drawing.Size(159, 24);
            this.lblTile.TabIndex = 0;
            this.lblTile.Text = "التحويلات المفضله";
            this.lblTile.Click += new System.EventHandler(this.label1_Click);
            // 
            // btnUse
            // 
            this.btnUse.Font = new System.Drawing.Font("Tahoma", 10F);
            this.btnUse.Location = new System.Drawing.Point(35, 62);
            this.btnUse.Name = "btnUse";
            this.btnUse.Size = new System.Drawing.Size(127, 30);
            this.btnUse.TabIndex = 1;
            this.btnUse.Text = "استخدام الزوج";
            this.btnUse.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            this.btnDelete.Font = new System.Drawing.Font("Tahoma", 10F);
            this.btnDelete.Location = new System.Drawing.Point(190, 62);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(127, 30);
            this.btnDelete.TabIndex = 2;
            this.btnDelete.Text = "حذف المحدد";
            this.btnDelete.UseVisualStyleBackColor = true;
            // 
            // lblHint
            // 
            this.lblHint.AutoSize = true;
            this.lblHint.Font = new System.Drawing.Font("Tahoma", 10F);
            this.lblHint.Location = new System.Drawing.Point(32, 345);
            this.lblHint.Name = "lblHint";
            this.lblHint.Size = new System.Drawing.Size(308, 21);
            this.lblHint.TabIndex = 4;
            this.lblHint.Text = "انقر نقرا مزدوجا على الصف لاستخدام الزوج";
            this.lblHint.Click += new System.EventHandler(this.label2_Click);
            // 
            // dgvFav
            // 
            this.dgvFav.AllowUserToAddRows = false;
            this.dgvFav.AllowUserToDeleteRows = false;
            this.dgvFav.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvFav.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFav.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colFrom,
            this.colTo});
            this.dgvFav.Location = new System.Drawing.Point(35, 113);
            this.dgvFav.MultiSelect = false;
            this.dgvFav.Name = "dgvFav";
            this.dgvFav.ReadOnly = true;
            this.dgvFav.RowTemplate.Height = 26;
            this.dgvFav.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvFav.Size = new System.Drawing.Size(374, 216);
            this.dgvFav.TabIndex = 5;
            // 
            // colFrom
            // 
            this.colFrom.DataPropertyName = "From";
            this.colFrom.HeaderText = "من عملة";
            this.colFrom.Name = "colFrom";
            this.colFrom.ReadOnly = true;
            // 
            // colTo
            // 
            this.colTo.DataPropertyName = "To";
            this.colTo.HeaderText = "الى عملة";
            this.colTo.Name = "colTo";
            this.colTo.ReadOnly = true;
            // 
            // FavoritesForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(757, 501);
            this.Controls.Add(this.dgvFav);
            this.Controls.Add(this.lblHint);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUse);
            this.Controls.Add(this.lblTile);
            this.Name = "FavoritesForm";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Text = "FavoritesForm";
            ((System.ComponentModel.ISupportInitialize)(this.dgvFav)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        private void label1_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        private void label2_Click(object sender, EventArgs e)
        {
            throw new NotImplementedException();
        }

        #endregion

        private System.Windows.Forms.Label lblTile;
        private System.Windows.Forms.Button btnUse;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Label lblHint;
        private System.Windows.Forms.DataGridView dgvFav;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFrom;
        private System.Windows.Forms.DataGridViewTextBoxColumn colTo;
    }
}