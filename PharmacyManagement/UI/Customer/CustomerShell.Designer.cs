namespace PharmacyApp.UI
{
    partial class CustomerShell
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.sidebar = new Guna.UI2.WinForms.Guna2GradientPanel();
            this.cartBadge = new Guna.UI2.WinForms.Guna2Panel();
            this.cartBadgeLabel = new System.Windows.Forms.Label();
            this.userChip = new Guna.UI2.WinForms.Guna2Panel();
            this.logoutButton = new Guna.UI2.WinForms.Guna2Button();
            this.roleLabel = new System.Windows.Forms.Label();
            this.nameLabel = new System.Windows.Forms.Label();
            this.initialPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.initialLabel = new System.Windows.Forms.Label();
            this.navOrdersButton = new Guna.UI2.WinForms.Guna2Button();
            this.navTrackerButton = new Guna.UI2.WinForms.Guna2Button();
            this.navCartButton = new Guna.UI2.WinForms.Guna2Button();
            this.navShopButton = new Guna.UI2.WinForms.Guna2Button();
            this.logoLabel = new System.Windows.Forms.Label();
            this.logoTile = new Guna.UI2.WinForms.Guna2Panel();
            this.logoIcon = new System.Windows.Forms.PictureBox();
            this.pageHost = new System.Windows.Forms.Panel();
            this.toastPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.toastLabel = new System.Windows.Forms.Label();
            this.toastTimer = new System.Windows.Forms.Timer(this.components);
            this.sidebar.SuspendLayout();
            this.cartBadge.SuspendLayout();
            this.userChip.SuspendLayout();
            this.initialPanel.SuspendLayout();
            this.logoTile.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.logoIcon)).BeginInit();
            this.toastPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // sidebar
            // 
            this.sidebar.Controls.Add(this.cartBadge);
            this.sidebar.Controls.Add(this.userChip);
            this.sidebar.Controls.Add(this.navOrdersButton);
            this.sidebar.Controls.Add(this.navTrackerButton);
            this.sidebar.Controls.Add(this.navCartButton);
            this.sidebar.Controls.Add(this.navShopButton);
            this.sidebar.Controls.Add(this.logoLabel);
            this.sidebar.Controls.Add(this.logoTile);
            this.sidebar.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidebar.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(95)))), ((int)(((byte)(191)))));
            this.sidebar.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.sidebar.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.sidebar.Location = new System.Drawing.Point(0, 0);
            this.sidebar.Name = "sidebar";
            this.sidebar.Size = new System.Drawing.Size(240, 800);
            this.sidebar.TabIndex = 2;
            // 
            // cartBadge
            // 
            this.cartBadge.BackColor = System.Drawing.Color.Transparent;
            this.cartBadge.BorderRadius = 11;
            this.cartBadge.Controls.Add(this.cartBadgeLabel);
            this.cartBadge.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(113)))), ((int)(((byte)(133)))));
            this.cartBadge.Location = new System.Drawing.Point(186, 164);
            this.cartBadge.Name = "cartBadge";
            this.cartBadge.Size = new System.Drawing.Size(22, 22);
            this.cartBadge.TabIndex = 7;
            this.cartBadge.Visible = false;
            // 
            // cartBadgeLabel
            // 
            this.cartBadgeLabel.BackColor = System.Drawing.Color.Transparent;
            this.cartBadgeLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.cartBadgeLabel.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cartBadgeLabel.ForeColor = System.Drawing.Color.White;
            this.cartBadgeLabel.Location = new System.Drawing.Point(0, 0);
            this.cartBadgeLabel.Name = "cartBadgeLabel";
            this.cartBadgeLabel.Size = new System.Drawing.Size(22, 22);
            this.cartBadgeLabel.TabIndex = 0;
            this.cartBadgeLabel.Text = "0";
            this.cartBadgeLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // userChip
            // 
            this.userChip.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.userChip.BackColor = System.Drawing.Color.Transparent;
            this.userChip.BorderRadius = 14;
            this.userChip.Controls.Add(this.logoutButton);
            this.userChip.Controls.Add(this.roleLabel);
            this.userChip.Controls.Add(this.nameLabel);
            this.userChip.Controls.Add(this.initialPanel);
            this.userChip.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.userChip.Location = new System.Drawing.Point(16, 724);
            this.userChip.Name = "userChip";
            this.userChip.Size = new System.Drawing.Size(208, 60);
            this.userChip.TabIndex = 6;
            // 
            // logoutButton
            // 
            this.logoutButton.Animated = true;
            this.logoutButton.BackColor = System.Drawing.Color.Transparent;
            this.logoutButton.BorderRadius = 8;
            this.logoutButton.FillColor = System.Drawing.Color.Transparent;
            this.logoutButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.logoutButton.ForeColor = System.Drawing.Color.White;
            this.logoutButton.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(116)))), ((int)(((byte)(204)))));
            this.logoutButton.Location = new System.Drawing.Point(148, 15);
            this.logoutButton.Name = "logoutButton";
            this.logoutButton.Size = new System.Drawing.Size(52, 30);
            this.logoutButton.TabIndex = 3;
            this.logoutButton.Text = "Back";
            this.logoutButton.Click += new System.EventHandler(this.logoutButton_Click);
            // 
            // roleLabel
            // 
            this.roleLabel.AutoSize = true;
            this.roleLabel.BackColor = System.Drawing.Color.Transparent;
            this.roleLabel.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.roleLabel.ForeColor = System.Drawing.Color.White;
            this.roleLabel.Location = new System.Drawing.Point(56, 32);
            this.roleLabel.Name = "roleLabel";
            this.roleLabel.Size = new System.Drawing.Size(56, 13);
            this.roleLabel.TabIndex = 0;
            this.roleLabel.Text = "Customer";
            // 
            // nameLabel
            // 
            this.nameLabel.AutoSize = false;
            this.nameLabel.BackColor = System.Drawing.Color.Transparent;
            this.nameLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nameLabel.ForeColor = System.Drawing.Color.White;
            this.nameLabel.Location = new System.Drawing.Point(56, 12);
            this.nameLabel.Name = "nameLabel";
            this.nameLabel.Size = new System.Drawing.Size(88, 15);
            this.nameLabel.AutoEllipsis = true;
            this.nameLabel.TabIndex = 0;
            this.nameLabel.Text = "Customer name";
            // 
            // initialPanel
            // 
            this.initialPanel.BackColor = System.Drawing.Color.Transparent;
            this.initialPanel.BorderRadius = 18;
            this.initialPanel.Controls.Add(this.initialLabel);
            this.initialPanel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(253)))), ((int)(((byte)(230)))), ((int)(((byte)(138)))));
            this.initialPanel.Location = new System.Drawing.Point(12, 12);
            this.initialPanel.Name = "initialPanel";
            this.initialPanel.Size = new System.Drawing.Size(36, 36);
            this.initialPanel.TabIndex = 0;
            // 
            // initialLabel
            // 
            this.initialLabel.BackColor = System.Drawing.Color.Transparent;
            this.initialLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.initialLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.initialLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(64)))), ((int)(((byte)(14)))));
            this.initialLabel.Location = new System.Drawing.Point(0, 0);
            this.initialLabel.Name = "initialLabel";
            this.initialLabel.Size = new System.Drawing.Size(36, 36);
            this.initialLabel.TabIndex = 0;
            this.initialLabel.Text = "N";
            this.initialLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // navOrdersButton
            // 
            this.navOrdersButton.Animated = true;
            this.navOrdersButton.BackColor = System.Drawing.Color.Transparent;
            this.navOrdersButton.BorderRadius = 12;
            this.navOrdersButton.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.navOrdersButton.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(228)))), ((int)(((byte)(247)))));
            this.navOrdersButton.CheckedState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(63)))), ((int)(((byte)(160)))));
            this.navOrdersButton.FillColor = System.Drawing.Color.Transparent;
            this.navOrdersButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.navOrdersButton.ForeColor = System.Drawing.Color.White;
            this.navOrdersButton.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(116)))), ((int)(((byte)(204)))));
            this.navOrdersButton.Location = new System.Drawing.Point(16, 256);
            this.navOrdersButton.Name = "navOrdersButton";
            this.navOrdersButton.Size = new System.Drawing.Size(208, 46);
            this.navOrdersButton.TabIndex = 5;
            this.navOrdersButton.Text = "  My orders";
            this.navOrdersButton.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.navOrdersButton.Click += new System.EventHandler(this.navOrdersButton_Click);
            // 
            // navTrackerButton
            // 
            this.navTrackerButton.Animated = true;
            this.navTrackerButton.BackColor = System.Drawing.Color.Transparent;
            this.navTrackerButton.BorderRadius = 12;
            this.navTrackerButton.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.navTrackerButton.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(228)))), ((int)(((byte)(247)))));
            this.navTrackerButton.CheckedState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(63)))), ((int)(((byte)(160)))));
            this.navTrackerButton.FillColor = System.Drawing.Color.Transparent;
            this.navTrackerButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.navTrackerButton.ForeColor = System.Drawing.Color.White;
            this.navTrackerButton.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(116)))), ((int)(((byte)(204)))));
            this.navTrackerButton.Location = new System.Drawing.Point(16, 204);
            this.navTrackerButton.Name = "navTrackerButton";
            this.navTrackerButton.Size = new System.Drawing.Size(208, 46);
            this.navTrackerButton.TabIndex = 4;
            this.navTrackerButton.Text = "  Prescription tracker";
            this.navTrackerButton.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.navTrackerButton.Click += new System.EventHandler(this.navTrackerButton_Click);
            // 
            // navCartButton
            // 
            this.navCartButton.Animated = true;
            this.navCartButton.BackColor = System.Drawing.Color.Transparent;
            this.navCartButton.BorderRadius = 12;
            this.navCartButton.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.navCartButton.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(228)))), ((int)(((byte)(247)))));
            this.navCartButton.CheckedState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(63)))), ((int)(((byte)(160)))));
            this.navCartButton.FillColor = System.Drawing.Color.Transparent;
            this.navCartButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.navCartButton.ForeColor = System.Drawing.Color.White;
            this.navCartButton.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(116)))), ((int)(((byte)(204)))));
            this.navCartButton.Location = new System.Drawing.Point(16, 152);
            this.navCartButton.Name = "navCartButton";
            this.navCartButton.Size = new System.Drawing.Size(208, 46);
            this.navCartButton.TabIndex = 3;
            this.navCartButton.Text = "  Cart";
            this.navCartButton.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.navCartButton.Click += new System.EventHandler(this.navCartButton_Click);
            // 
            // navShopButton
            // 
            this.navShopButton.Animated = true;
            this.navShopButton.BackColor = System.Drawing.Color.Transparent;
            this.navShopButton.BorderRadius = 12;
            this.navShopButton.ButtonMode = Guna.UI2.WinForms.Enums.ButtonMode.RadioButton;
            this.navShopButton.CheckedState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(228)))), ((int)(((byte)(247)))));
            this.navShopButton.CheckedState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(63)))), ((int)(((byte)(160)))));
            this.navShopButton.FillColor = System.Drawing.Color.Transparent;
            this.navShopButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.navShopButton.ForeColor = System.Drawing.Color.White;
            this.navShopButton.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(157)))), ((int)(((byte)(116)))), ((int)(((byte)(204)))));
            this.navShopButton.Location = new System.Drawing.Point(16, 100);
            this.navShopButton.Name = "navShopButton";
            this.navShopButton.Size = new System.Drawing.Size(208, 46);
            this.navShopButton.TabIndex = 2;
            this.navShopButton.Text = "  Medicines";
            this.navShopButton.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            this.navShopButton.Click += new System.EventHandler(this.navShopButton_Click);
            // 
            // logoLabel
            // 
            this.logoLabel.AutoSize = true;
            this.logoLabel.BackColor = System.Drawing.Color.Transparent;
            this.logoLabel.Font = new System.Drawing.Font("Segoe UI", 15F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.logoLabel.ForeColor = System.Drawing.Color.White;
            this.logoLabel.Location = new System.Drawing.Point(66, 32);
            this.logoLabel.Name = "logoLabel";
            this.logoLabel.Size = new System.Drawing.Size(126, 28);
            this.logoLabel.TabIndex = 0;
            this.logoLabel.Text = "PharmaCare";
            // 
            // logoTile
            // 
            this.logoTile.BackColor = System.Drawing.Color.Transparent;
            this.logoTile.BorderRadius = 12;
            this.logoTile.Controls.Add(this.logoIcon);
            this.logoTile.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(60)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.logoTile.Location = new System.Drawing.Point(20, 28);
            this.logoTile.Name = "logoTile";
            this.logoTile.Size = new System.Drawing.Size(38, 38);
            this.logoTile.TabIndex = 0;
            // 
            // logoIcon
            // 
            this.logoIcon.BackColor = System.Drawing.Color.Transparent;
            this.logoIcon.Location = new System.Drawing.Point(8, 8);
            this.logoIcon.Name = "logoIcon";
            this.logoIcon.Size = new System.Drawing.Size(22, 22);
            this.logoIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.logoIcon.TabIndex = 0;
            this.logoIcon.TabStop = false;
            // 
            // pageHost
            // 
            this.pageHost.BackColor = System.Drawing.Color.Thistle;
            this.pageHost.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pageHost.Location = new System.Drawing.Point(240, 0);
            this.pageHost.Name = "pageHost";
            this.pageHost.Padding = new System.Windows.Forms.Padding(36, 28, 36, 28);
            this.pageHost.Size = new System.Drawing.Size(1040, 800);
            this.pageHost.TabIndex = 1;
            this.pageHost.Paint += new System.Windows.Forms.PaintEventHandler(this.pageHost_Paint);
            // 
            // toastPanel
            // 
            this.toastPanel.BorderRadius = 14;
            this.toastPanel.Controls.Add(this.toastLabel);
            this.toastPanel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.toastPanel.Location = new System.Drawing.Point(500, 700);
            this.toastPanel.Name = "toastPanel";
            this.toastPanel.Size = new System.Drawing.Size(300, 44);
            this.toastPanel.TabIndex = 0;
            this.toastPanel.Visible = false;
            // 
            // toastLabel
            // 
            this.toastLabel.BackColor = System.Drawing.Color.Transparent;
            this.toastLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.toastLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.toastLabel.ForeColor = System.Drawing.Color.White;
            this.toastLabel.Location = new System.Drawing.Point(0, 0);
            this.toastLabel.Name = "toastLabel";
            this.toastLabel.Size = new System.Drawing.Size(300, 44);
            this.toastLabel.TabIndex = 0;
            this.toastLabel.Text = "Message";
            this.toastLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // toastTimer
            // 
            this.toastTimer.Interval = 3000;
            this.toastTimer.Tick += new System.EventHandler(this.toastTimer_Tick);
            // 
            // CustomerShell
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(247)))), ((int)(((byte)(253)))));
            this.ClientSize = new System.Drawing.Size(1280, 800);
            this.Controls.Add(this.toastPanel);
            this.Controls.Add(this.pageHost);
            this.Controls.Add(this.sidebar);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.MinimumSize = new System.Drawing.Size(1100, 700);
            this.Name = "CustomerShell";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PharmaCare";
            this.sidebar.ResumeLayout(false);
            this.sidebar.PerformLayout();
            this.cartBadge.ResumeLayout(false);
            this.userChip.ResumeLayout(false);
            this.userChip.PerformLayout();
            this.initialPanel.ResumeLayout(false);
            this.logoTile.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.logoIcon)).EndInit();
            this.toastPanel.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2GradientPanel sidebar;
        private Guna.UI2.WinForms.Guna2Panel logoTile;
        private System.Windows.Forms.PictureBox logoIcon;
        private System.Windows.Forms.Label logoLabel;
        private Guna.UI2.WinForms.Guna2Button navShopButton;
        private Guna.UI2.WinForms.Guna2Button navCartButton;
        private Guna.UI2.WinForms.Guna2Button navTrackerButton;
        private Guna.UI2.WinForms.Guna2Button navOrdersButton;
        private Guna.UI2.WinForms.Guna2Panel cartBadge;
        private System.Windows.Forms.Label cartBadgeLabel;
        private Guna.UI2.WinForms.Guna2Panel userChip;
        private Guna.UI2.WinForms.Guna2Panel initialPanel;
        private System.Windows.Forms.Label initialLabel;
        private System.Windows.Forms.Label nameLabel;
        private System.Windows.Forms.Label roleLabel;
        private Guna.UI2.WinForms.Guna2Button logoutButton;
        private System.Windows.Forms.Panel pageHost;
        private Guna.UI2.WinForms.Guna2Panel toastPanel;
        private System.Windows.Forms.Label toastLabel;
        private System.Windows.Forms.Timer toastTimer;
    }
}
