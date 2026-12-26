namespace PharmacyApp.UI
{
    partial class RequestsPage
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
            this.pageTitleLabel = new System.Windows.Forms.Label();
            this.pageSubtitleLabel = new System.Windows.Forms.Label();
            this.listPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.detailCard = new Guna.UI2.WinForms.Guna2Panel();
            this.titleLabel = new System.Windows.Forms.Label();
            this.infoLabel = new System.Windows.Forms.Label();
            this.itemsGrid = new System.Windows.Forms.DataGridView();
            this.checkPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.checkLabel = new System.Windows.Forms.Label();
            this.approveButton = new Guna.UI2.WinForms.Guna2Button();
            this.rejectButton = new Guna.UI2.WinForms.Guna2Button();
            this.emptyLabel = new System.Windows.Forms.Label();
            this.detailCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.itemsGrid)).BeginInit();
            this.checkPanel.SuspendLayout();
            this.SuspendLayout();
            //
            // pageTitleLabel
            //
            this.pageTitleLabel.AutoSize = true;
            this.pageTitleLabel.BackColor = System.Drawing.Color.Transparent;
            this.pageTitleLabel.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pageTitleLabel.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.pageTitleLabel.Location = new System.Drawing.Point(0, 0);
            this.pageTitleLabel.Name = "pageTitleLabel";
            this.pageTitleLabel.Size = new System.Drawing.Size(299, 37);
            this.pageTitleLabel.TabIndex = 0;
            this.pageTitleLabel.Text = "Prescription requests";
            //
            // pageSubtitleLabel
            //
            this.pageSubtitleLabel.AutoSize = true;
            this.pageSubtitleLabel.BackColor = System.Drawing.Color.Transparent;
            this.pageSubtitleLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.pageSubtitleLabel.Location = new System.Drawing.Point(2, 42);
            this.pageSubtitleLabel.Name = "pageSubtitleLabel";
            this.pageSubtitleLabel.Size = new System.Drawing.Size(380, 19);
            this.pageSubtitleLabel.TabIndex = 1;
            this.pageSubtitleLabel.Text = "Check each request against the prescription, then approve or reject.";
            //
            // listPanel
            //
            this.listPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)));
            this.listPanel.AutoScroll = true;
            this.listPanel.BackColor = System.Drawing.Color.Transparent;
            this.listPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.listPanel.Location = new System.Drawing.Point(0, 84);
            this.listPanel.Name = "listPanel";
            this.listPanel.Size = new System.Drawing.Size(336, 574);
            this.listPanel.TabIndex = 2;
            this.listPanel.WrapContents = false;
            //
            // detailCard
            //
            this.detailCard.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.detailCard.BackColor = System.Drawing.Color.Transparent;
            this.detailCard.BorderRadius = 16;
            this.detailCard.Controls.Add(this.rejectButton);
            this.detailCard.Controls.Add(this.approveButton);
            this.detailCard.Controls.Add(this.checkPanel);
            this.detailCard.Controls.Add(this.itemsGrid);
            this.detailCard.Controls.Add(this.infoLabel);
            this.detailCard.Controls.Add(this.titleLabel);
            this.detailCard.FillColor = System.Drawing.Color.White;
            this.detailCard.Location = new System.Drawing.Point(354, 84);
            this.detailCard.Name = "detailCard";
            this.detailCard.ShadowDecoration.Enabled = true;
            this.detailCard.Size = new System.Drawing.Size(614, 574);
            this.detailCard.TabIndex = 3;
            //
            // titleLabel
            //
            this.titleLabel.AutoSize = true;
            this.titleLabel.BackColor = System.Drawing.Color.Transparent;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.titleLabel.Location = new System.Drawing.Point(22, 18);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(162, 30);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Request #1000";
            //
            // infoLabel
            //
            this.infoLabel.AutoEllipsis = true;
            this.infoLabel.BackColor = System.Drawing.Color.Transparent;
            this.infoLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.infoLabel.Location = new System.Drawing.Point(24, 52);
            this.infoLabel.Name = "infoLabel";
            this.infoLabel.Size = new System.Drawing.Size(566, 22);
            this.infoLabel.TabIndex = 1;
            this.infoLabel.Text = "Customer and prescription details";
            //
            // itemsGrid
            //
            this.itemsGrid.AllowUserToAddRows = false;
            this.itemsGrid.AllowUserToDeleteRows = false;
            this.itemsGrid.BackgroundColor = System.Drawing.Color.White;
            this.itemsGrid.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.itemsGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.itemsGrid.Location = new System.Drawing.Point(24, 84);
            this.itemsGrid.Name = "itemsGrid";
            this.itemsGrid.ReadOnly = true;
            this.itemsGrid.RowHeadersVisible = false;
            this.itemsGrid.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.itemsGrid.Size = new System.Drawing.Size(566, 296);
            this.itemsGrid.TabIndex = 2;
            //
            // checkPanel
            //
            this.checkPanel.BackColor = System.Drawing.Color.Transparent;
            this.checkPanel.BorderRadius = 12;
            this.checkPanel.Controls.Add(this.checkLabel);
            this.checkPanel.FillColor = System.Drawing.Color.FromArgb(220, 252, 231);
            this.checkPanel.Location = new System.Drawing.Point(24, 396);
            this.checkPanel.Name = "checkPanel";
            this.checkPanel.Size = new System.Drawing.Size(566, 56);
            this.checkPanel.TabIndex = 3;
            //
            // checkLabel
            //
            this.checkLabel.BackColor = System.Drawing.Color.Transparent;
            this.checkLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.checkLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkLabel.ForeColor = System.Drawing.Color.FromArgb(22, 101, 52);
            this.checkLabel.Location = new System.Drawing.Point(0, 0);
            this.checkLabel.Name = "checkLabel";
            this.checkLabel.Padding = new System.Windows.Forms.Padding(18, 0, 18, 0);
            this.checkLabel.Size = new System.Drawing.Size(566, 56);
            this.checkLabel.TabIndex = 0;
            this.checkLabel.Text = "All checks passed. Safe to approve.";
            this.checkLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            //
            // approveButton
            //
            this.approveButton.Animated = true;
            this.approveButton.BorderRadius = 12;
            this.approveButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(229, 222, 240);
            this.approveButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(138, 131, 153);
            this.approveButton.FillColor = System.Drawing.Color.FromArgb(22, 163, 74);
            this.approveButton.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.approveButton.ForeColor = System.Drawing.Color.White;
            this.approveButton.HoverState.FillColor = System.Drawing.Color.FromArgb(21, 128, 61);
            this.approveButton.Location = new System.Drawing.Point(24, 476);
            this.approveButton.Name = "approveButton";
            this.approveButton.Size = new System.Drawing.Size(276, 50);
            this.approveButton.TabIndex = 4;
            this.approveButton.Text = "Approve and sell";
            this.approveButton.Click += new System.EventHandler(this.approveButton_Click);
            //
            // rejectButton
            //
            this.rejectButton.Animated = true;
            this.rejectButton.BorderRadius = 12;
            this.rejectButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(229, 222, 240);
            this.rejectButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(138, 131, 153);
            this.rejectButton.FillColor = System.Drawing.Color.FromArgb(254, 226, 226);
            this.rejectButton.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rejectButton.ForeColor = System.Drawing.Color.FromArgb(185, 28, 28);
            this.rejectButton.Location = new System.Drawing.Point(314, 476);
            this.rejectButton.Name = "rejectButton";
            this.rejectButton.Size = new System.Drawing.Size(276, 50);
            this.rejectButton.TabIndex = 5;
            this.rejectButton.Text = "Reject";
            this.rejectButton.Click += new System.EventHandler(this.rejectButton_Click);
            //
            // emptyLabel
            //
            this.emptyLabel.Anchor = System.Windows.Forms.AnchorStyles.None;
            this.emptyLabel.BackColor = System.Drawing.Color.Transparent;
            this.emptyLabel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.emptyLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.emptyLabel.Location = new System.Drawing.Point(184, 320);
            this.emptyLabel.Name = "emptyLabel";
            this.emptyLabel.Size = new System.Drawing.Size(600, 30);
            this.emptyLabel.TabIndex = 4;
            this.emptyLabel.Text = "All caught up. No pending requests.";
            this.emptyLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.emptyLabel.Visible = false;
            //
            // RequestsPage
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.emptyLabel);
            this.Controls.Add(this.detailCard);
            this.Controls.Add(this.listPanel);
            this.Controls.Add(this.pageSubtitleLabel);
            this.Controls.Add(this.pageTitleLabel);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "RequestsPage";
            this.Size = new System.Drawing.Size(968, 670);
            this.detailCard.ResumeLayout(false);
            this.detailCard.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.itemsGrid)).EndInit();
            this.checkPanel.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label pageTitleLabel;
        private System.Windows.Forms.Label pageSubtitleLabel;
        private System.Windows.Forms.FlowLayoutPanel listPanel;
        private Guna.UI2.WinForms.Guna2Panel detailCard;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label infoLabel;
        private System.Windows.Forms.DataGridView itemsGrid;
        private Guna.UI2.WinForms.Guna2Panel checkPanel;
        private System.Windows.Forms.Label checkLabel;
        private Guna.UI2.WinForms.Guna2Button approveButton;
        private Guna.UI2.WinForms.Guna2Button rejectButton;
        private System.Windows.Forms.Label emptyLabel;
    }
}
