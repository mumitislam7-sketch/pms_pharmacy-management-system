namespace PharmacyManagement.UI.Pharmacist.Forms
{
    partial class PharmacistShell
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
            this.sidebarPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.contentPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.dashboardButton = new Guna.UI2.WinForms.Guna2Button();
            this.requestsButton = new Guna.UI2.WinForms.Guna2Button();
            this.stockButton = new Guna.UI2.WinForms.Guna2Button();
            this.historyButton = new Guna.UI2.WinForms.Guna2Button();
            this.newSaleButton = new Guna.UI2.WinForms.Guna2Button();
            this.userNamelabel = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.requestsBadge = new Guna.UI2.WinForms.Guna2CircleButton();
            this.sidebarPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // sidebarPanel
            // 
            this.sidebarPanel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(95)))), ((int)(((byte)(191)))));
            this.sidebarPanel.Controls.Add(this.requestsBadge);
            this.sidebarPanel.Controls.Add(this.userNamelabel);
            this.sidebarPanel.Controls.Add(this.newSaleButton);
            this.sidebarPanel.Controls.Add(this.historyButton);
            this.sidebarPanel.Controls.Add(this.stockButton);
            this.sidebarPanel.Controls.Add(this.dashboardButton);
            this.sidebarPanel.Controls.Add(this.requestsButton);
            this.sidebarPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.sidebarPanel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(95)))), ((int)(((byte)(191)))));
            this.sidebarPanel.Location = new System.Drawing.Point(0, 0);
            this.sidebarPanel.Name = "sidebarPanel";
            this.sidebarPanel.Size = new System.Drawing.Size(220, 679);
            this.sidebarPanel.TabIndex = 0;
            // 
            // contentPanel
            // 
            this.contentPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.contentPanel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(247)))), ((int)(((byte)(253)))));
            this.contentPanel.ForeColor = System.Drawing.Color.White;
            this.contentPanel.Location = new System.Drawing.Point(220, 0);
            this.contentPanel.Name = "contentPanel";
            this.contentPanel.Size = new System.Drawing.Size(964, 679);
            this.contentPanel.TabIndex = 0;
            this.contentPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.contentPanel_Paint);
            // 
            // dashboardButton
            // 
            this.dashboardButton.BorderRadius = 10;
            this.dashboardButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.dashboardButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.dashboardButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.dashboardButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.dashboardButton.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(95)))), ((int)(((byte)(191)))));
            this.dashboardButton.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.dashboardButton.ForeColor = System.Drawing.Color.White;
            this.dashboardButton.Location = new System.Drawing.Point(10, 90);
            this.dashboardButton.Name = "dashboardButton";
            this.dashboardButton.Size = new System.Drawing.Size(200, 44);
            this.dashboardButton.TabIndex = 0;
            this.dashboardButton.Text = "Dashboard";
            this.dashboardButton.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // requestsButton
            // 
            this.requestsButton.BorderRadius = 10;
            this.requestsButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.requestsButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.requestsButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.requestsButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.requestsButton.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(95)))), ((int)(((byte)(191)))));
            this.requestsButton.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.requestsButton.ForeColor = System.Drawing.Color.White;
            this.requestsButton.Location = new System.Drawing.Point(10, 140);
            this.requestsButton.Name = "requestsButton";
            this.requestsButton.Size = new System.Drawing.Size(200, 44);
            this.requestsButton.TabIndex = 1;
            this.requestsButton.Text = "Requests";
            this.requestsButton.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // stockButton
            // 
            this.stockButton.BorderRadius = 10;
            this.stockButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.stockButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.stockButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.stockButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.stockButton.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(95)))), ((int)(((byte)(191)))));
            this.stockButton.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.stockButton.ForeColor = System.Drawing.Color.White;
            this.stockButton.Location = new System.Drawing.Point(10, 240);
            this.stockButton.Name = "stockButton";
            this.stockButton.Size = new System.Drawing.Size(200, 44);
            this.stockButton.TabIndex = 2;
            this.stockButton.Text = "Stock";
            this.stockButton.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // historyButton
            // 
            this.historyButton.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(95)))), ((int)(((byte)(191)))));
            this.historyButton.BorderRadius = 10;
            this.historyButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.historyButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.historyButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.historyButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.historyButton.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(95)))), ((int)(((byte)(191)))));
            this.historyButton.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.historyButton.ForeColor = System.Drawing.Color.White;
            this.historyButton.Location = new System.Drawing.Point(10, 290);
            this.historyButton.Name = "historyButton";
            this.historyButton.Size = new System.Drawing.Size(200, 44);
            this.historyButton.TabIndex = 3;
            this.historyButton.Text = "Sales history";
            this.historyButton.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // newSaleButton
            // 
            this.newSaleButton.BorderRadius = 10;
            this.newSaleButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.newSaleButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.newSaleButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.newSaleButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.newSaleButton.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(95)))), ((int)(((byte)(191)))));
            this.newSaleButton.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.newSaleButton.ForeColor = System.Drawing.Color.White;
            this.newSaleButton.Location = new System.Drawing.Point(10, 190);
            this.newSaleButton.Name = "newSaleButton";
            this.newSaleButton.Size = new System.Drawing.Size(200, 44);
            this.newSaleButton.TabIndex = 4;
            this.newSaleButton.Text = "New sale";
            this.newSaleButton.TextAlign = System.Windows.Forms.HorizontalAlignment.Left;
            // 
            // userNamelabel
            // 
            this.userNamelabel.BackColor = System.Drawing.Color.Transparent;
            this.userNamelabel.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.userNamelabel.ForeColor = System.Drawing.Color.White;
            this.userNamelabel.Location = new System.Drawing.Point(20, 35);
            this.userNamelabel.Name = "userNamelabel";
            this.userNamelabel.Size = new System.Drawing.Size(100, 27);
            this.userNamelabel.TabIndex = 5;
            this.userNamelabel.Text = "Pharmacist";
            // 
            // requestsBadge
            // 
            this.requestsBadge.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.requestsBadge.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.requestsBadge.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.requestsBadge.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.requestsBadge.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(113)))), ((int)(((byte)(133)))));
            this.requestsBadge.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Bold);
            this.requestsBadge.ForeColor = System.Drawing.Color.White;
            this.requestsBadge.Location = new System.Drawing.Point(172, 150);
            this.requestsBadge.Name = "requestsBadge";
            this.requestsBadge.ShadowDecoration.Mode = Guna.UI2.WinForms.Enums.ShadowMode.Circle;
            this.requestsBadge.Size = new System.Drawing.Size(28, 28);
            this.requestsBadge.TabIndex = 1;
            this.requestsBadge.Text = "3";
            // 
            // PharmacistShell
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1184, 679);
            this.Controls.Add(this.contentPanel);
            this.Controls.Add(this.sidebarPanel);
            this.Name = "PharmacistShell";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PharmaCare";
            this.sidebarPanel.ResumeLayout(false);
            this.sidebarPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel sidebarPanel;
        private Guna.UI2.WinForms.Guna2Panel contentPanel;
        private Guna.UI2.WinForms.Guna2Button dashboardButton;
        private Guna.UI2.WinForms.Guna2Button historyButton;
        private Guna.UI2.WinForms.Guna2Button stockButton;
        private Guna.UI2.WinForms.Guna2Button requestsButton;
        private Guna.UI2.WinForms.Guna2Button newSaleButton;
        private Guna.UI2.WinForms.Guna2HtmlLabel userNamelabel;
        private Guna.UI2.WinForms.Guna2CircleButton requestsBadge;
    }
}