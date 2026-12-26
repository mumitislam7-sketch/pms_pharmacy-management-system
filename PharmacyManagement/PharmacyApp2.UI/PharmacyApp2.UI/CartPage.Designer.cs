namespace PharmacyApp.UI
{
    partial class CartPage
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
            this.contentPanel = new System.Windows.Forms.Panel();
            this.cartCard = new Guna.UI2.WinForms.Guna2Panel();
            this.cartGrid = new System.Windows.Forms.DataGridView();
            this.summaryCard = new Guna.UI2.WinForms.Guna2Panel();
            this.totalCaption = new System.Windows.Forms.Label();
            this.totalLabel = new System.Windows.Forms.Label();
            this.noteLabel = new System.Windows.Forms.Label();
            this.checkoutButton = new Guna.UI2.WinForms.Guna2Button();
            this.rxPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.rxTitleLabel = new System.Windows.Forms.Label();
            this.rxHintLabel = new System.Windows.Forms.Label();
            this.trackingBox = new Guna.UI2.WinForms.Guna2TextBox();
            this.bannerPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.bannerLabel = new System.Windows.Forms.Label();
            this.emptyPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.emptyTitleLabel = new System.Windows.Forms.Label();
            this.emptyHintLabel = new System.Windows.Forms.Label();
            this.contentPanel.SuspendLayout();
            this.cartCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.cartGrid)).BeginInit();
            this.summaryCard.SuspendLayout();
            this.rxPanel.SuspendLayout();
            this.bannerPanel.SuspendLayout();
            this.emptyPanel.SuspendLayout();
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
            this.titleLabel.Size = new System.Drawing.Size(120, 37);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Your cart";
            // 
            // subtitleLabel
            // 
            this.subtitleLabel.AutoSize = true;
            this.subtitleLabel.BackColor = System.Drawing.Color.Transparent;
            this.subtitleLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.subtitleLabel.Location = new System.Drawing.Point(2, 42);
            this.subtitleLabel.Name = "subtitleLabel";
            this.subtitleLabel.Size = new System.Drawing.Size(260, 19);
            this.subtitleLabel.TabIndex = 1;
            this.subtitleLabel.Text = "Review your items, then check out.";
            // 
            // contentPanel
            // 
            this.contentPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.contentPanel.BackColor = System.Drawing.Color.Transparent;
            this.contentPanel.Controls.Add(this.rxPanel);
            this.contentPanel.Controls.Add(this.summaryCard);
            this.contentPanel.Controls.Add(this.cartCard);
            this.contentPanel.Location = new System.Drawing.Point(0, 84);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Size = new System.Drawing.Size(968, 512);
            this.contentPanel.TabIndex = 2;
            // 
            // cartCard
            // 
            this.cartCard.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.cartCard.BackColor = System.Drawing.Color.Transparent;
            this.cartCard.BorderRadius = 16;
            this.cartCard.Controls.Add(this.cartGrid);
            this.cartCard.FillColor = System.Drawing.Color.White;
            this.cartCard.Location = new System.Drawing.Point(0, 0);
            this.cartCard.Name = "cartCard";
            this.cartCard.ShadowDecoration.Enabled = true;
            this.cartCard.Size = new System.Drawing.Size(620, 430);
            this.cartCard.TabIndex = 0;
            // 
            // cartGrid
            // 
            this.cartGrid.AllowUserToAddRows = false;
            this.cartGrid.AllowUserToDeleteRows = false;
            this.cartGrid.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.cartGrid.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.cartGrid.BackgroundColor = System.Drawing.Color.White;
            this.cartGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.cartGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.cartGrid.Location = new System.Drawing.Point(14, 14);
            this.cartGrid.Name = "cartGrid";
            this.cartGrid.RowHeadersVisible = false;
            this.cartGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.cartGrid.Size = new System.Drawing.Size(592, 402);
            this.cartGrid.TabIndex = 0;
            this.cartGrid.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.cartGrid_CellContentClick);
            this.cartGrid.CellEndEdit += new System.Windows.Forms.DataGridViewCellEventHandler(this.cartGrid_CellEndEdit);
            // 
            // summaryCard
            // 
            this.summaryCard.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.summaryCard.BackColor = System.Drawing.Color.Transparent;
            this.summaryCard.BorderRadius = 16;
            this.summaryCard.Controls.Add(this.checkoutButton);
            this.summaryCard.Controls.Add(this.noteLabel);
            this.summaryCard.Controls.Add(this.totalLabel);
            this.summaryCard.Controls.Add(this.totalCaption);
            this.summaryCard.FillColor = System.Drawing.Color.White;
            this.summaryCard.Location = new System.Drawing.Point(644, 0);
            this.summaryCard.Name = "summaryCard";
            this.summaryCard.ShadowDecoration.Enabled = true;
            this.summaryCard.Size = new System.Drawing.Size(324, 190);
            this.summaryCard.TabIndex = 1;
            // 
            // totalCaption
            // 
            this.totalCaption.AutoSize = true;
            this.totalCaption.BackColor = System.Drawing.Color.Transparent;
            this.totalCaption.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.totalCaption.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.totalCaption.Location = new System.Drawing.Point(20, 18);
            this.totalCaption.Name = "totalCaption";
            this.totalCaption.Size = new System.Drawing.Size(40, 15);
            this.totalCaption.TabIndex = 0;
            this.totalCaption.Text = "TOTAL";
            // 
            // totalLabel
            // 
            this.totalLabel.AutoSize = true;
            this.totalLabel.BackColor = System.Drawing.Color.Transparent;
            this.totalLabel.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.totalLabel.ForeColor = System.Drawing.Color.FromArgb(107, 63, 160);
            this.totalLabel.Location = new System.Drawing.Point(18, 40);
            this.totalLabel.Name = "totalLabel";
            this.totalLabel.Size = new System.Drawing.Size(130, 45);
            this.totalLabel.TabIndex = 1;
            this.totalLabel.Text = "Tk 0.00";
            // 
            // noteLabel
            // 
            this.noteLabel.BackColor = System.Drawing.Color.Transparent;
            this.noteLabel.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.noteLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.noteLabel.Location = new System.Drawing.Point(20, 92);
            this.noteLabel.Name = "noteLabel";
            this.noteLabel.Size = new System.Drawing.Size(284, 32);
            this.noteLabel.TabIndex = 2;
            this.noteLabel.Text = "Nothing is charged until the pharmacist approves your request.";
            // 
            // checkoutButton
            // 
            this.checkoutButton.Animated = true;
            this.checkoutButton.BorderRadius = 12;
            this.checkoutButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(229, 222, 240);
            this.checkoutButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(138, 131, 153);
            this.checkoutButton.FillColor = System.Drawing.Color.FromArgb(139, 95, 191);
            this.checkoutButton.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkoutButton.ForeColor = System.Drawing.Color.White;
            this.checkoutButton.HoverState.FillColor = System.Drawing.Color.FromArgb(107, 63, 160);
            this.checkoutButton.Location = new System.Drawing.Point(20, 132);
            this.checkoutButton.Name = "checkoutButton";
            this.checkoutButton.Size = new System.Drawing.Size(284, 44);
            this.checkoutButton.TabIndex = 3;
            this.checkoutButton.Text = "Buy now";
            this.checkoutButton.Click += new System.EventHandler(this.checkoutButton_Click);
            // 
            // rxPanel
            // 
            this.rxPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.rxPanel.BackColor = System.Drawing.Color.Transparent;
            this.rxPanel.BorderRadius = 16;
            this.rxPanel.Controls.Add(this.trackingBox);
            this.rxPanel.Controls.Add(this.rxHintLabel);
            this.rxPanel.Controls.Add(this.rxTitleLabel);
            this.rxPanel.FillColor = System.Drawing.Color.FromArgb(204, 251, 241);
            this.rxPanel.Location = new System.Drawing.Point(644, 206);
            this.rxPanel.Name = "rxPanel";
            this.rxPanel.Size = new System.Drawing.Size(324, 160);
            this.rxPanel.TabIndex = 2;
            // 
            // rxTitleLabel
            // 
            this.rxTitleLabel.AutoSize = true;
            this.rxTitleLabel.BackColor = System.Drawing.Color.Transparent;
            this.rxTitleLabel.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rxTitleLabel.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.rxTitleLabel.Location = new System.Drawing.Point(16, 14);
            this.rxTitleLabel.Name = "rxTitleLabel";
            this.rxTitleLabel.Size = new System.Drawing.Size(150, 19);
            this.rxTitleLabel.TabIndex = 0;
            this.rxTitleLabel.Text = "Prescription needed";
            // 
            // rxHintLabel
            // 
            this.rxHintLabel.BackColor = System.Drawing.Color.Transparent;
            this.rxHintLabel.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rxHintLabel.ForeColor = System.Drawing.Color.FromArgb(15, 118, 110);
            this.rxHintLabel.Location = new System.Drawing.Point(16, 40);
            this.rxHintLabel.Name = "rxHintLabel";
            this.rxHintLabel.Size = new System.Drawing.Size(292, 36);
            this.rxHintLabel.TabIndex = 1;
            this.rxHintLabel.Text = "Your cart has a prescription medicine. Enter the tracking number from your prescription.";
            // 
            // trackingBox
            // 
            this.trackingBox.BorderColor = System.Drawing.Color.FromArgb(13, 148, 136);
            this.trackingBox.BorderRadius = 12;
            this.trackingBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.trackingBox.DefaultText = "";
            this.trackingBox.FillColor = System.Drawing.Color.White;
            this.trackingBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(13, 148, 136);
            this.trackingBox.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.trackingBox.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.trackingBox.Location = new System.Drawing.Point(16, 98);
            this.trackingBox.Name = "trackingBox";
            this.trackingBox.PlaceholderForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.trackingBox.PlaceholderText = "e.g. RX-1001";
            this.trackingBox.SelectedText = "";
            this.trackingBox.Size = new System.Drawing.Size(292, 44);
            this.trackingBox.TabIndex = 2;
            // 
            // bannerPanel
            // 
            this.bannerPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.bannerPanel.BackColor = System.Drawing.Color.Transparent;
            this.bannerPanel.BorderRadius = 12;
            this.bannerPanel.Controls.Add(this.bannerLabel);
            this.bannerPanel.FillColor = System.Drawing.Color.FromArgb(220, 252, 231);
            this.bannerPanel.Location = new System.Drawing.Point(0, 606);
            this.bannerPanel.Name = "bannerPanel";
            this.bannerPanel.Size = new System.Drawing.Size(968, 52);
            this.bannerPanel.TabIndex = 3;
            // 
            // bannerLabel
            // 
            this.bannerLabel.BackColor = System.Drawing.Color.Transparent;
            this.bannerLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bannerLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bannerLabel.ForeColor = System.Drawing.Color.FromArgb(22, 101, 52);
            this.bannerLabel.Location = new System.Drawing.Point(0, 0);
            this.bannerLabel.Name = "bannerLabel";
            this.bannerLabel.Padding = new System.Windows.Forms.Padding(18, 0, 18, 0);
            this.bannerLabel.Size = new System.Drawing.Size(968, 52);
            this.bannerLabel.TabIndex = 0;
            this.bannerLabel.Text = "Message appears here";
            this.bannerLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // emptyPanel
            // 
            this.emptyPanel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.emptyPanel.BackColor = System.Drawing.Color.Transparent;
            this.emptyPanel.BorderRadius = 16;
            this.emptyPanel.Controls.Add(this.emptyHintLabel);
            this.emptyPanel.Controls.Add(this.emptyTitleLabel);
            this.emptyPanel.FillColor = System.Drawing.Color.White;
            this.emptyPanel.Location = new System.Drawing.Point(224, 150);
            this.emptyPanel.Name = "emptyPanel";
            this.emptyPanel.ShadowDecoration.Enabled = true;
            this.emptyPanel.Size = new System.Drawing.Size(520, 240);
            this.emptyPanel.TabIndex = 4;
            this.emptyPanel.Visible = false;
            // 
            // emptyTitleLabel
            // 
            this.emptyTitleLabel.BackColor = System.Drawing.Color.Transparent;
            this.emptyTitleLabel.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.emptyTitleLabel.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.emptyTitleLabel.Location = new System.Drawing.Point(0, 82);
            this.emptyTitleLabel.Name = "emptyTitleLabel";
            this.emptyTitleLabel.Size = new System.Drawing.Size(520, 34);
            this.emptyTitleLabel.TabIndex = 0;
            this.emptyTitleLabel.Text = "Your cart is empty";
            this.emptyTitleLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // emptyHintLabel
            // 
            this.emptyHintLabel.BackColor = System.Drawing.Color.Transparent;
            this.emptyHintLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.emptyHintLabel.Location = new System.Drawing.Point(0, 122);
            this.emptyHintLabel.Name = "emptyHintLabel";
            this.emptyHintLabel.Size = new System.Drawing.Size(520, 24);
            this.emptyHintLabel.TabIndex = 1;
            this.emptyHintLabel.Text = "Add medicines from the Shop to get started.";
            this.emptyHintLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // CartPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.contentPanel);
            this.Controls.Add(this.emptyPanel);
            this.Controls.Add(this.bannerPanel);
            this.Controls.Add(this.subtitleLabel);
            this.Controls.Add(this.titleLabel);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "CartPage";
            this.Size = new System.Drawing.Size(968, 670);
            this.contentPanel.ResumeLayout(false);
            this.cartCard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.cartGrid)).EndInit();
            this.summaryCard.ResumeLayout(false);
            this.summaryCard.PerformLayout();
            this.rxPanel.ResumeLayout(false);
            this.rxPanel.PerformLayout();
            this.bannerPanel.ResumeLayout(false);
            this.emptyPanel.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label subtitleLabel;
        private System.Windows.Forms.Panel contentPanel;
        private Guna.UI2.WinForms.Guna2Panel cartCard;
        private System.Windows.Forms.DataGridView cartGrid;
        private Guna.UI2.WinForms.Guna2Panel summaryCard;
        private System.Windows.Forms.Label totalCaption;
        private System.Windows.Forms.Label totalLabel;
        private System.Windows.Forms.Label noteLabel;
        private Guna.UI2.WinForms.Guna2Button checkoutButton;
        private Guna.UI2.WinForms.Guna2Panel rxPanel;
        private System.Windows.Forms.Label rxTitleLabel;
        private System.Windows.Forms.Label rxHintLabel;
        private Guna.UI2.WinForms.Guna2TextBox trackingBox;
        private Guna.UI2.WinForms.Guna2Panel bannerPanel;
        private System.Windows.Forms.Label bannerLabel;
        private Guna.UI2.WinForms.Guna2Panel emptyPanel;
        private System.Windows.Forms.Label emptyTitleLabel;
        private System.Windows.Forms.Label emptyHintLabel;
    }
}