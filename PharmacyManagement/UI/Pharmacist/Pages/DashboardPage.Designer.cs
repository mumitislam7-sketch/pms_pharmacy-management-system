namespace PharmacyManagement.UI.Pharmacist.Pages
{
    partial class DashboardPage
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle3 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pendingCard = new Guna.UI2.WinForms.Guna2Panel();
            this.pendingTitleLabel = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.pendingValueLabel = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.expiringCard = new Guna.UI2.WinForms.Guna2Panel();
            this.expiringTitleLabel = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.guna2HtmlLabel2 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lowStockCard = new Guna.UI2.WinForms.Guna2Panel();
            this.lowStockTitleLabel = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lowStockValueLabel = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.salesCard = new Guna.UI2.WinForms.Guna2Panel();
            this.salesTitleLabel = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.salesValueLabel = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.lowStockAlert = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2HtmlLabel1 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.dashboardTitleLabel = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.expiryAlert = new Guna.UI2.WinForms.Guna2Panel();
            this.guna2HtmlLabel4 = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.pendingListLabel = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.pendingGrid = new Guna.UI2.WinForms.Guna2DataGridView();
            this.pendingCard.SuspendLayout();
            this.expiringCard.SuspendLayout();
            this.lowStockCard.SuspendLayout();
            this.salesCard.SuspendLayout();
            this.lowStockAlert.SuspendLayout();
            this.expiryAlert.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pendingGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // pendingCard
            // 
            this.pendingCard.BorderRadius = 12;
            this.pendingCard.Controls.Add(this.pendingTitleLabel);
            this.pendingCard.Controls.Add(this.pendingValueLabel);
            this.pendingCard.FillColor = System.Drawing.Color.White;
            this.pendingCard.Location = new System.Drawing.Point(25, 80);
            this.pendingCard.Name = "pendingCard";
            this.pendingCard.Size = new System.Drawing.Size(210, 110);
            this.pendingCard.TabIndex = 0;
            // 
            // pendingTitleLabel
            // 
            this.pendingTitleLabel.BackColor = System.Drawing.Color.Transparent;
            this.pendingTitleLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.pendingTitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.pendingTitleLabel.Location = new System.Drawing.Point(18, 70);
            this.pendingTitleLabel.Name = "pendingTitleLabel";
            this.pendingTitleLabel.Size = new System.Drawing.Size(116, 22);
            this.pendingTitleLabel.TabIndex = 2;
            this.pendingTitleLabel.Text = "Pending requests";
            // 
            // pendingValueLabel
            // 
            this.pendingValueLabel.BackColor = System.Drawing.Color.Transparent;
            this.pendingValueLabel.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.pendingValueLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(95)))), ((int)(((byte)(191)))));
            this.pendingValueLabel.Location = new System.Drawing.Point(18, 18);
            this.pendingValueLabel.Name = "pendingValueLabel";
            this.pendingValueLabel.Size = new System.Drawing.Size(21, 47);
            this.pendingValueLabel.TabIndex = 1;
            this.pendingValueLabel.Text = "3";
            this.pendingValueLabel.Click += new System.EventHandler(this.guna2HtmlLabel1_Click);
            // 
            // expiringCard
            // 
            this.expiringCard.BorderRadius = 12;
            this.expiringCard.Controls.Add(this.expiringTitleLabel);
            this.expiringCard.Controls.Add(this.guna2HtmlLabel2);
            this.expiringCard.FillColor = System.Drawing.Color.White;
            this.expiringCard.Location = new System.Drawing.Point(726, 80);
            this.expiringCard.Name = "expiringCard";
            this.expiringCard.Size = new System.Drawing.Size(210, 110);
            this.expiringCard.TabIndex = 1;
            // 
            // expiringTitleLabel
            // 
            this.expiringTitleLabel.BackColor = System.Drawing.Color.Transparent;
            this.expiringTitleLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.expiringTitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.expiringTitleLabel.Location = new System.Drawing.Point(18, 71);
            this.expiringTitleLabel.Name = "expiringTitleLabel";
            this.expiringTitleLabel.Size = new System.Drawing.Size(93, 22);
            this.expiringTitleLabel.TabIndex = 2;
            this.expiringTitleLabel.Text = "Expiring soon";
            // 
            // guna2HtmlLabel2
            // 
            this.guna2HtmlLabel2.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel2.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.guna2HtmlLabel2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(95)))), ((int)(((byte)(191)))));
            this.guna2HtmlLabel2.Location = new System.Drawing.Point(18, 18);
            this.guna2HtmlLabel2.Name = "guna2HtmlLabel2";
            this.guna2HtmlLabel2.Size = new System.Drawing.Size(21, 47);
            this.guna2HtmlLabel2.TabIndex = 1;
            this.guna2HtmlLabel2.Text = "2";
            // 
            // lowStockCard
            // 
            this.lowStockCard.BorderRadius = 12;
            this.lowStockCard.Controls.Add(this.lowStockTitleLabel);
            this.lowStockCard.Controls.Add(this.lowStockValueLabel);
            this.lowStockCard.FillColor = System.Drawing.Color.White;
            this.lowStockCard.Location = new System.Drawing.Point(492, 80);
            this.lowStockCard.Name = "lowStockCard";
            this.lowStockCard.Size = new System.Drawing.Size(210, 110);
            this.lowStockCard.TabIndex = 2;
            // 
            // lowStockTitleLabel
            // 
            this.lowStockTitleLabel.BackColor = System.Drawing.Color.Transparent;
            this.lowStockTitleLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lowStockTitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.lowStockTitleLabel.Location = new System.Drawing.Point(18, 70);
            this.lowStockTitleLabel.Name = "lowStockTitleLabel";
            this.lowStockTitleLabel.Size = new System.Drawing.Size(68, 22);
            this.lowStockTitleLabel.TabIndex = 5;
            this.lowStockTitleLabel.Text = "Low stock";
            this.lowStockTitleLabel.Click += new System.EventHandler(this.guna2HtmlLabel3_Click);
            // 
            // lowStockValueLabel
            // 
            this.lowStockValueLabel.BackColor = System.Drawing.Color.Transparent;
            this.lowStockValueLabel.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.lowStockValueLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(95)))), ((int)(((byte)(191)))));
            this.lowStockValueLabel.Location = new System.Drawing.Point(18, 18);
            this.lowStockValueLabel.Name = "lowStockValueLabel";
            this.lowStockValueLabel.Size = new System.Drawing.Size(21, 47);
            this.lowStockValueLabel.TabIndex = 1;
            this.lowStockValueLabel.Text = "5";
            // 
            // salesCard
            // 
            this.salesCard.BorderRadius = 12;
            this.salesCard.Controls.Add(this.salesTitleLabel);
            this.salesCard.Controls.Add(this.salesValueLabel);
            this.salesCard.FillColor = System.Drawing.Color.White;
            this.salesCard.Location = new System.Drawing.Point(258, 80);
            this.salesCard.Name = "salesCard";
            this.salesCard.Size = new System.Drawing.Size(210, 110);
            this.salesCard.TabIndex = 3;
            // 
            // salesTitleLabel
            // 
            this.salesTitleLabel.BackColor = System.Drawing.Color.Transparent;
            this.salesTitleLabel.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.salesTitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.salesTitleLabel.Location = new System.Drawing.Point(18, 71);
            this.salesTitleLabel.Name = "salesTitleLabel";
            this.salesTitleLabel.Size = new System.Drawing.Size(89, 22);
            this.salesTitleLabel.TabIndex = 2;
            this.salesTitleLabel.Text = "Today’s sales";
            // 
            // salesValueLabel
            // 
            this.salesValueLabel.BackColor = System.Drawing.Color.Transparent;
            this.salesValueLabel.Font = new System.Drawing.Font("Segoe UI", 22F, System.Drawing.FontStyle.Bold);
            this.salesValueLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(95)))), ((int)(((byte)(191)))));
            this.salesValueLabel.Location = new System.Drawing.Point(18, 18);
            this.salesValueLabel.Name = "salesValueLabel";
            this.salesValueLabel.Size = new System.Drawing.Size(39, 47);
            this.salesValueLabel.TabIndex = 1;
            this.salesValueLabel.Text = "12";
            // 
            // lowStockAlert
            // 
            this.lowStockAlert.BorderRadius = 10;
            this.lowStockAlert.Controls.Add(this.guna2HtmlLabel1);
            this.lowStockAlert.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(243)))), ((int)(((byte)(199)))));
            this.lowStockAlert.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lowStockAlert.Location = new System.Drawing.Point(25, 220);
            this.lowStockAlert.Name = "lowStockAlert";
            this.lowStockAlert.Size = new System.Drawing.Size(912, 48);
            this.lowStockAlert.TabIndex = 4;
            // 
            // guna2HtmlLabel1
            // 
            this.guna2HtmlLabel1.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel1.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.guna2HtmlLabel1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(64)))), ((int)(((byte)(14)))));
            this.guna2HtmlLabel1.Location = new System.Drawing.Point(16, 14);
            this.guna2HtmlLabel1.Name = "guna2HtmlLabel1";
            this.guna2HtmlLabel1.Size = new System.Drawing.Size(298, 22);
            this.guna2HtmlLabel1.TabIndex = 0;
            this.guna2HtmlLabel1.Text = "Paracetamol 500 mg is running low (sample)";
            // 
            // dashboardTitleLabel
            // 
            this.dashboardTitleLabel.BackColor = System.Drawing.Color.Transparent;
            this.dashboardTitleLabel.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.dashboardTitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.dashboardTitleLabel.Location = new System.Drawing.Point(24, 24);
            this.dashboardTitleLabel.Name = "dashboardTitleLabel";
            this.dashboardTitleLabel.Size = new System.Drawing.Size(152, 42);
            this.dashboardTitleLabel.TabIndex = 5;
            this.dashboardTitleLabel.Text = "Dashboard";
            // 
            // expiryAlert
            // 
            this.expiryAlert.BorderRadius = 10;
            this.expiryAlert.Controls.Add(this.guna2HtmlLabel4);
            this.expiryAlert.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.expiryAlert.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.expiryAlert.Location = new System.Drawing.Point(24, 280);
            this.expiryAlert.Name = "expiryAlert";
            this.expiryAlert.Size = new System.Drawing.Size(912, 48);
            this.expiryAlert.TabIndex = 6;
            // 
            // guna2HtmlLabel4
            // 
            this.guna2HtmlLabel4.BackColor = System.Drawing.Color.Transparent;
            this.guna2HtmlLabel4.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.guna2HtmlLabel4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.guna2HtmlLabel4.Location = new System.Drawing.Point(16, 14);
            this.guna2HtmlLabel4.Name = "guna2HtmlLabel4";
            this.guna2HtmlLabel4.Size = new System.Drawing.Size(280, 22);
            this.guna2HtmlLabel4.TabIndex = 0;
            this.guna2HtmlLabel4.Text = "Amoxicillin 250 mg expires soon (sample)";
            // 
            // pendingListLabel
            // 
            this.pendingListLabel.BackColor = System.Drawing.Color.Transparent;
            this.pendingListLabel.Font = new System.Drawing.Font("Segoe UI Semibold", 13F);
            this.pendingListLabel.Location = new System.Drawing.Point(24, 345);
            this.pendingListLabel.Name = "pendingListLabel";
            this.pendingListLabel.Size = new System.Drawing.Size(150, 27);
            this.pendingListLabel.TabIndex = 7;
            this.pendingListLabel.Text = "Pending requests";
            // 
            // pendingGrid
            // 
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.White;
            this.pendingGrid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle1;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.471698F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.pendingGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.pendingGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle3.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle3.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.471698F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle3.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle3.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.pendingGrid.DefaultCellStyle = dataGridViewCellStyle3;
            this.pendingGrid.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.pendingGrid.Location = new System.Drawing.Point(24, 380);
            this.pendingGrid.Name = "pendingGrid";
            this.pendingGrid.RowHeadersVisible = false;
            this.pendingGrid.RowHeadersWidth = 45;
            this.pendingGrid.Size = new System.Drawing.Size(912, 180);
            this.pendingGrid.TabIndex = 8;
            this.pendingGrid.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.pendingGrid.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.471698F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pendingGrid.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.pendingGrid.ThemeStyle.HeaderStyle.Height = 4;
            this.pendingGrid.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.471698F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            // 
            // DashboardPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(247)))), ((int)(((byte)(253)))));
            this.Controls.Add(this.pendingGrid);
            this.Controls.Add(this.pendingListLabel);
            this.Controls.Add(this.expiryAlert);
            this.Controls.Add(this.dashboardTitleLabel);
            this.Controls.Add(this.lowStockAlert);
            this.Controls.Add(this.salesCard);
            this.Controls.Add(this.lowStockCard);
            this.Controls.Add(this.expiringCard);
            this.Controls.Add(this.pendingCard);
            this.Location = new System.Drawing.Point(726, 80);
            this.Name = "DashboardPage";
            this.Size = new System.Drawing.Size(960, 680);
            this.pendingCard.ResumeLayout(false);
            this.pendingCard.PerformLayout();
            this.expiringCard.ResumeLayout(false);
            this.expiringCard.PerformLayout();
            this.lowStockCard.ResumeLayout(false);
            this.lowStockCard.PerformLayout();
            this.salesCard.ResumeLayout(false);
            this.salesCard.PerformLayout();
            this.lowStockAlert.ResumeLayout(false);
            this.lowStockAlert.PerformLayout();
            this.expiryAlert.ResumeLayout(false);
            this.expiryAlert.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.pendingGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel pendingCard;
        private Guna.UI2.WinForms.Guna2HtmlLabel pendingValueLabel;
        private Guna.UI2.WinForms.Guna2HtmlLabel pendingTitleLabel;
        private Guna.UI2.WinForms.Guna2Panel expiringCard;
        private Guna.UI2.WinForms.Guna2HtmlLabel expiringTitleLabel;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel2;
        private Guna.UI2.WinForms.Guna2Panel lowStockCard;
        private Guna.UI2.WinForms.Guna2HtmlLabel lowStockTitleLabel;
        private Guna.UI2.WinForms.Guna2HtmlLabel lowStockValueLabel;
        private Guna.UI2.WinForms.Guna2Panel salesCard;
        private Guna.UI2.WinForms.Guna2HtmlLabel salesTitleLabel;
        private Guna.UI2.WinForms.Guna2HtmlLabel salesValueLabel;
        private Guna.UI2.WinForms.Guna2Panel lowStockAlert;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel1;
        private Guna.UI2.WinForms.Guna2HtmlLabel dashboardTitleLabel;
        private Guna.UI2.WinForms.Guna2Panel expiryAlert;
        private Guna.UI2.WinForms.Guna2HtmlLabel guna2HtmlLabel4;
        private Guna.UI2.WinForms.Guna2HtmlLabel pendingListLabel;
        private Guna.UI2.WinForms.Guna2DataGridView pendingGrid;
    }
}
