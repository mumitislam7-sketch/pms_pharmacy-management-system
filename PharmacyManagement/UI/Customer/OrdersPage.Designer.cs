namespace PharmacyApp.UI
{
    partial class OrdersPage
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Component Designer generated code

        private void InitializeComponent()
        {
            this.titleLabel = new System.Windows.Forms.Label();
            this.subtitleLabel = new System.Windows.Forms.Label();
            this.ordersCard = new Guna.UI2.WinForms.Guna2Panel();
            this.ordersGrid = new System.Windows.Forms.DataGridView();
            this.emptyLabel = new System.Windows.Forms.Label();
            this.ordersCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.ordersGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // titleLabel
            // 
            this.titleLabel.AutoSize = true;
            this.titleLabel.BackColor = System.Drawing.Color.Transparent;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.titleLabel.Location = new System.Drawing.Point(0, 0);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(130, 37);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "My orders";
            // 
            // subtitleLabel
            // 
            this.subtitleLabel.AutoSize = true;
            this.subtitleLabel.BackColor = System.Drawing.Color.Transparent;
            this.subtitleLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.subtitleLabel.Location = new System.Drawing.Point(2, 42);
            this.subtitleLabel.Name = "subtitleLabel";
            this.subtitleLabel.Size = new System.Drawing.Size(420, 19);
            this.subtitleLabel.TabIndex = 1;
            this.subtitleLabel.Text = "Your purchases and prescription requests. Pending ones can be cancelled.";
            // 
            // ordersCard
            // 
            this.ordersCard.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ordersCard.BackColor = System.Drawing.Color.Transparent;
            this.ordersCard.BorderRadius = 16;
            this.ordersCard.Controls.Add(this.ordersGrid);
            this.ordersCard.FillColor = System.Drawing.Color.White;
            this.ordersCard.Location = new System.Drawing.Point(0, 84);
            this.ordersCard.Name = "ordersCard";
            this.ordersCard.ShadowDecoration.Enabled = true;
            this.ordersCard.Size = new System.Drawing.Size(968, 574);
            this.ordersCard.TabIndex = 2;
            // 
            // ordersGrid
            // 
            this.ordersGrid.AllowUserToAddRows = false;
            this.ordersGrid.AllowUserToDeleteRows = false;
            this.ordersGrid.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.ordersGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.ordersGrid.BackgroundColor = System.Drawing.Color.White;
            this.ordersGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.ordersGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.ordersGrid.Location = new System.Drawing.Point(14, 14);
            this.ordersGrid.Name = "ordersGrid";
            this.ordersGrid.ReadOnly = true;
            this.ordersGrid.RowHeadersVisible = false;
            this.ordersGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.ordersGrid.Size = new System.Drawing.Size(940, 546);
            this.ordersGrid.TabIndex = 0;
            this.ordersGrid.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.ordersGrid_CellContentClick);
            // 
            // emptyLabel
            // 
            this.emptyLabel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.emptyLabel.BackColor = System.Drawing.Color.White;
            this.emptyLabel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.emptyLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.emptyLabel.Location = new System.Drawing.Point(184, 330);
            this.emptyLabel.Name = "emptyLabel";
            this.emptyLabel.Size = new System.Drawing.Size(600, 30);
            this.emptyLabel.TabIndex = 3;
            this.emptyLabel.Text = "You have no orders yet. Start from the Medicines page.";
            this.emptyLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.emptyLabel.Visible = false;
            // 
            // OrdersPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.emptyLabel);
            this.Controls.Add(this.ordersCard);
            this.Controls.Add(this.subtitleLabel);
            this.Controls.Add(this.titleLabel);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "OrdersPage";
            this.Size = new System.Drawing.Size(968, 670);
            this.ordersCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.ordersGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label subtitleLabel;
        private Guna.UI2.WinForms.Guna2Panel ordersCard;
        private System.Windows.Forms.DataGridView ordersGrid;
        private System.Windows.Forms.Label emptyLabel;
    }
}