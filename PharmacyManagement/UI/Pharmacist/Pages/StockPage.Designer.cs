namespace PharmacyManagement.UI.Pharmacist.Pages
{
    partial class StockPage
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.stockTitleLabel = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.addMedicineButton = new Guna.UI2.WinForms.Guna2Button();
            this.restockButton = new Guna.UI2.WinForms.Guna2Button();
            this.stockGrid = new Guna.UI2.WinForms.Guna2DataGridView();
            ((System.ComponentModel.ISupportInitialize)(this.stockGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // stockTitleLabel
            // 
            this.stockTitleLabel.BackColor = System.Drawing.Color.Transparent;
            this.stockTitleLabel.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.stockTitleLabel.Location = new System.Drawing.Point(24, 24);
            this.stockTitleLabel.Name = "stockTitleLabel";
            this.stockTitleLabel.Size = new System.Drawing.Size(78, 42);
            this.stockTitleLabel.TabIndex = 0;
            this.stockTitleLabel.Text = "Stock";
            // 
            // addMedicineButton
            // 
            this.addMedicineButton.BorderRadius = 10;
            this.addMedicineButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.addMedicineButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.addMedicineButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.addMedicineButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.addMedicineButton.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(95)))), ((int)(((byte)(191)))));
            this.addMedicineButton.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.addMedicineButton.ForeColor = System.Drawing.Color.White;
            this.addMedicineButton.Location = new System.Drawing.Point(590, 30);
            this.addMedicineButton.Name = "addMedicineButton";
            this.addMedicineButton.Size = new System.Drawing.Size(160, 40);
            this.addMedicineButton.TabIndex = 1;
            this.addMedicineButton.Text = "Add medicine";
            // 
            // restockButton
            // 
            this.restockButton.BorderRadius = 10;
            this.restockButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.restockButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.restockButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.restockButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.restockButton.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(95)))), ((int)(((byte)(191)))));
            this.restockButton.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.restockButton.ForeColor = System.Drawing.Color.White;
            this.restockButton.Location = new System.Drawing.Point(766, 30);
            this.restockButton.Name = "restockButton";
            this.restockButton.Size = new System.Drawing.Size(170, 40);
            this.restockButton.TabIndex = 2;
            this.restockButton.Text = "Restock";
            // 
            // stockGrid
            // 
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.White;
            this.stockGrid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.471698F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.stockGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.stockGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.471698F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.stockGrid.DefaultCellStyle = dataGridViewCellStyle6;
            this.stockGrid.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.stockGrid.Location = new System.Drawing.Point(24, 100);
            this.stockGrid.Name = "stockGrid";
            this.stockGrid.RowHeadersVisible = false;
            this.stockGrid.RowHeadersWidth = 45;
            this.stockGrid.Size = new System.Drawing.Size(912, 450);
            this.stockGrid.TabIndex = 3;
            this.stockGrid.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.stockGrid.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.471698F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.stockGrid.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.stockGrid.ThemeStyle.HeaderStyle.Height = 4;
            this.stockGrid.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.471698F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.stockGrid.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.stockGrid_CellContentClick);
            // 
            // StockPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(247)))), ((int)(((byte)(253)))));
            this.Controls.Add(this.stockGrid);
            this.Controls.Add(this.restockButton);
            this.Controls.Add(this.addMedicineButton);
            this.Controls.Add(this.stockTitleLabel);
            this.Name = "StockPage";
            this.Size = new System.Drawing.Size(960, 680);
            this.Load += new System.EventHandler(this.StockPage_Load);
            ((System.ComponentModel.ISupportInitialize)(this.stockGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2HtmlLabel stockTitleLabel;
        private Guna.UI2.WinForms.Guna2Button addMedicineButton;
        private Guna.UI2.WinForms.Guna2Button restockButton;
        private Guna.UI2.WinForms.Guna2DataGridView stockGrid;
    }
}
