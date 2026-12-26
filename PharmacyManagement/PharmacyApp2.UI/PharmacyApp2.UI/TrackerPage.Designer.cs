namespace PharmacyApp.UI
{
    partial class TrackerPage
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
            this.trackBox = new Guna.UI2.WinForms.Guna2TextBox();
            this.checkButton = new Guna.UI2.WinForms.Guna2Button();
            this.resultCard = new Guna.UI2.WinForms.Guna2Panel();
            this.linesPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.linesCaption = new System.Windows.Forms.Label();
            this.dividerLine = new System.Windows.Forms.Panel();
            this.countLabel = new System.Windows.Forms.Label();
            this.countCaption = new System.Windows.Forms.Label();
            this.daysLabel = new System.Windows.Forms.Label();
            this.daysCaption = new System.Windows.Forms.Label();
            this.validLabel = new System.Windows.Forms.Label();
            this.validCaption = new System.Windows.Forms.Label();
            this.statusHost = new System.Windows.Forms.Panel();
            this.statusCaption = new System.Windows.Forms.Label();
            this.patientLabel = new System.Windows.Forms.Label();
            this.patientCaption = new System.Windows.Forms.Label();
            this.bannerPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.bannerLabel = new System.Windows.Forms.Label();
            this.resultCard.SuspendLayout();
            this.bannerPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // titleLabel
            // 
            this.titleLabel.AutoSize = true;
            this.titleLabel.BackColor = System.Drawing.Color.Transparent;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.titleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.titleLabel.Location = new System.Drawing.Point(0, 0);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(271, 37);
            this.titleLabel.TabIndex = 0;
            this.titleLabel.Text = "Prescription tracker";
            // 
            // subtitleLabel
            // 
            this.subtitleLabel.AutoSize = true;
            this.subtitleLabel.BackColor = System.Drawing.Color.Transparent;
            this.subtitleLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.subtitleLabel.Location = new System.Drawing.Point(2, 42);
            this.subtitleLabel.Name = "subtitleLabel";
            this.subtitleLabel.Size = new System.Drawing.Size(429, 19);
            this.subtitleLabel.TabIndex = 1;
            this.subtitleLabel.Text = "Enter your tracking number to see what you bought and what is left.";
            // 
            // trackBox
            // 
            this.trackBox.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(222)))), ((int)(((byte)(240)))));
            this.trackBox.BorderRadius = 12;
            this.trackBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.trackBox.DefaultText = "";
            this.trackBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(95)))), ((int)(((byte)(191)))));
            this.trackBox.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.trackBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.trackBox.Location = new System.Drawing.Point(0, 84);
            this.trackBox.Name = "trackBox";
            this.trackBox.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.trackBox.PlaceholderText = "Tracking number, e.g. RX-1001";
            this.trackBox.SelectedText = "";
            this.trackBox.Size = new System.Drawing.Size(420, 46);
            this.trackBox.TabIndex = 2;
            // 
            // checkButton
            // 
            this.checkButton.Animated = true;
            this.checkButton.BorderRadius = 12;
            this.checkButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(222)))), ((int)(((byte)(240)))));
            this.checkButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(131)))), ((int)(((byte)(153)))));
            this.checkButton.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(95)))), ((int)(((byte)(191)))));
            this.checkButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.checkButton.ForeColor = System.Drawing.Color.White;
            this.checkButton.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(63)))), ((int)(((byte)(160)))));
            this.checkButton.Location = new System.Drawing.Point(436, 84);
            this.checkButton.Name = "checkButton";
            this.checkButton.Size = new System.Drawing.Size(140, 46);
            this.checkButton.TabIndex = 3;
            this.checkButton.Text = "Check";
            this.checkButton.Click += new System.EventHandler(this.checkButton_Click);
            // 
            // resultCard
            // 
            this.resultCard.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.resultCard.BackColor = System.Drawing.Color.Transparent;
            this.resultCard.BorderRadius = 16;
            this.resultCard.Controls.Add(this.linesPanel);
            this.resultCard.Controls.Add(this.linesCaption);
            this.resultCard.Controls.Add(this.dividerLine);
            this.resultCard.Controls.Add(this.countLabel);
            this.resultCard.Controls.Add(this.countCaption);
            this.resultCard.Controls.Add(this.daysLabel);
            this.resultCard.Controls.Add(this.daysCaption);
            this.resultCard.Controls.Add(this.validLabel);
            this.resultCard.Controls.Add(this.validCaption);
            this.resultCard.Controls.Add(this.statusHost);
            this.resultCard.Controls.Add(this.statusCaption);
            this.resultCard.Controls.Add(this.patientLabel);
            this.resultCard.Controls.Add(this.patientCaption);
            this.resultCard.FillColor = System.Drawing.Color.White;
            this.resultCard.Location = new System.Drawing.Point(0, 152);
            this.resultCard.Name = "resultCard";
            this.resultCard.ShadowDecoration.Enabled = true;
            this.resultCard.Size = new System.Drawing.Size(968, 444);
            this.resultCard.TabIndex = 4;
            // 
            // linesPanel
            // 
            this.linesPanel.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.linesPanel.AutoScroll = true;
            this.linesPanel.BackColor = System.Drawing.Color.Transparent;
            this.linesPanel.FlowDirection = System.Windows.Forms.FlowDirection.TopDown;
            this.linesPanel.Location = new System.Drawing.Point(24, 124);
            this.linesPanel.Name = "linesPanel";
            this.linesPanel.Size = new System.Drawing.Size(920, 304);
            this.linesPanel.TabIndex = 12;
            this.linesPanel.WrapContents = false;
            // 
            // linesCaption
            // 
            this.linesCaption.AutoSize = true;
            this.linesCaption.BackColor = System.Drawing.Color.Transparent;
            this.linesCaption.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.linesCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.linesCaption.Location = new System.Drawing.Point(24, 100);
            this.linesCaption.Name = "linesCaption";
            this.linesCaption.Size = new System.Drawing.Size(207, 15);
            this.linesCaption.TabIndex = 11;
            this.linesCaption.Text = "MEDICINES ON THIS PRESCRIPTION";
            // 
            // dividerLine
            // 
            this.dividerLine.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(222)))), ((int)(((byte)(240)))));
            this.dividerLine.Location = new System.Drawing.Point(24, 82);
            this.dividerLine.Name = "dividerLine";
            this.dividerLine.Size = new System.Drawing.Size(920, 1);
            this.dividerLine.TabIndex = 10;
            // 
            // countLabel
            // 
            this.countLabel.AutoSize = true;
            this.countLabel.BackColor = System.Drawing.Color.Transparent;
            this.countLabel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.countLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.countLabel.Location = new System.Drawing.Point(810, 38);
            this.countLabel.Name = "countLabel";
            this.countLabel.Size = new System.Drawing.Size(61, 20);
            this.countLabel.TabIndex = 9;
            this.countLabel.Text = "0 items";
            // 
            // countCaption
            // 
            this.countCaption.AutoSize = true;
            this.countCaption.BackColor = System.Drawing.Color.Transparent;
            this.countCaption.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.countCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.countCaption.Location = new System.Drawing.Point(810, 20);
            this.countCaption.Name = "countCaption";
            this.countCaption.Size = new System.Drawing.Size(70, 15);
            this.countCaption.TabIndex = 8;
            this.countCaption.Text = "MEDICINES";
            // 
            // daysLabel
            // 
            this.daysLabel.AutoSize = true;
            this.daysLabel.BackColor = System.Drawing.Color.Transparent;
            this.daysLabel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.daysLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.daysLabel.Location = new System.Drawing.Point(650, 38);
            this.daysLabel.Name = "daysLabel";
            this.daysLabel.Size = new System.Drawing.Size(54, 20);
            this.daysLabel.TabIndex = 7;
            this.daysLabel.Text = "0 days";
            // 
            // daysCaption
            // 
            this.daysCaption.AutoSize = true;
            this.daysCaption.BackColor = System.Drawing.Color.Transparent;
            this.daysCaption.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.daysCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.daysCaption.Location = new System.Drawing.Point(650, 20);
            this.daysCaption.Name = "daysCaption";
            this.daysCaption.Size = new System.Drawing.Size(63, 15);
            this.daysCaption.TabIndex = 6;
            this.daysCaption.Text = "TIME LEFT";
            // 
            // validLabel
            // 
            this.validLabel.AutoSize = true;
            this.validLabel.BackColor = System.Drawing.Color.Transparent;
            this.validLabel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.validLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.validLabel.Location = new System.Drawing.Point(470, 38);
            this.validLabel.Name = "validLabel";
            this.validLabel.Size = new System.Drawing.Size(95, 20);
            this.validLabel.TabIndex = 5;
            this.validLabel.Text = "00 Jan 0000";
            // 
            // validCaption
            // 
            this.validCaption.AutoSize = true;
            this.validCaption.BackColor = System.Drawing.Color.Transparent;
            this.validCaption.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.validCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.validCaption.Location = new System.Drawing.Point(470, 20);
            this.validCaption.Name = "validCaption";
            this.validCaption.Size = new System.Drawing.Size(79, 15);
            this.validCaption.TabIndex = 4;
            this.validCaption.Text = "VALID UNTIL";
            // 
            // statusHost
            // 
            this.statusHost.BackColor = System.Drawing.Color.Transparent;
            this.statusHost.Location = new System.Drawing.Point(260, 38);
            this.statusHost.Name = "statusHost";
            this.statusHost.Size = new System.Drawing.Size(190, 28);
            this.statusHost.TabIndex = 3;
            // 
            // statusCaption
            // 
            this.statusCaption.AutoSize = true;
            this.statusCaption.BackColor = System.Drawing.Color.Transparent;
            this.statusCaption.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.statusCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.statusCaption.Location = new System.Drawing.Point(260, 20);
            this.statusCaption.Name = "statusCaption";
            this.statusCaption.Size = new System.Drawing.Size(50, 15);
            this.statusCaption.TabIndex = 2;
            this.statusCaption.Text = "STATUS";
            // 
            // patientLabel
            // 
            this.patientLabel.AutoSize = true;
            this.patientLabel.BackColor = System.Drawing.Color.Transparent;
            this.patientLabel.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.patientLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.patientLabel.Location = new System.Drawing.Point(24, 38);
            this.patientLabel.Name = "patientLabel";
            this.patientLabel.Size = new System.Drawing.Size(112, 21);
            this.patientLabel.TabIndex = 1;
            this.patientLabel.Text = "Patient name";
            // 
            // patientCaption
            // 
            this.patientCaption.AutoSize = true;
            this.patientCaption.BackColor = System.Drawing.Color.Transparent;
            this.patientCaption.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.patientCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.patientCaption.Location = new System.Drawing.Point(24, 20);
            this.patientCaption.Name = "patientCaption";
            this.patientCaption.Size = new System.Drawing.Size(53, 15);
            this.patientCaption.TabIndex = 0;
            this.patientCaption.Text = "PATIENT";
            // 
            // bannerPanel
            // 
            this.bannerPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.bannerPanel.BackColor = System.Drawing.Color.Transparent;
            this.bannerPanel.BorderRadius = 12;
            this.bannerPanel.Controls.Add(this.bannerLabel);
            this.bannerPanel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.bannerPanel.Location = new System.Drawing.Point(0, 608);
            this.bannerPanel.Name = "bannerPanel";
            this.bannerPanel.Size = new System.Drawing.Size(968, 52);
            this.bannerPanel.TabIndex = 5;
            // 
            // bannerLabel
            // 
            this.bannerLabel.BackColor = System.Drawing.Color.Transparent;
            this.bannerLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.bannerLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bannerLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.bannerLabel.Location = new System.Drawing.Point(0, 0);
            this.bannerLabel.Name = "bannerLabel";
            this.bannerLabel.Padding = new System.Windows.Forms.Padding(18, 0, 18, 0);
            this.bannerLabel.Size = new System.Drawing.Size(968, 52);
            this.bannerLabel.TabIndex = 0;
            this.bannerLabel.Text = "Message appears here";
            this.bannerLabel.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // TrackerPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.bannerPanel);
            this.Controls.Add(this.resultCard);
            this.Controls.Add(this.checkButton);
            this.Controls.Add(this.trackBox);
            this.Controls.Add(this.subtitleLabel);
            this.Controls.Add(this.titleLabel);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "TrackerPage";
            this.Size = new System.Drawing.Size(968, 670);
            this.resultCard.ResumeLayout(false);
            this.resultCard.PerformLayout();
            this.bannerPanel.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label subtitleLabel;
        private Guna.UI2.WinForms.Guna2TextBox trackBox;
        private Guna.UI2.WinForms.Guna2Button checkButton;
        private Guna.UI2.WinForms.Guna2Panel resultCard;
        private System.Windows.Forms.Label patientCaption;
        private System.Windows.Forms.Label patientLabel;
        private System.Windows.Forms.Label statusCaption;
        private System.Windows.Forms.Panel statusHost;
        private System.Windows.Forms.Label validCaption;
        private System.Windows.Forms.Label validLabel;
        private System.Windows.Forms.Label daysCaption;
        private System.Windows.Forms.Label daysLabel;
        private System.Windows.Forms.Label countCaption;
        private System.Windows.Forms.Label countLabel;
        private System.Windows.Forms.Panel dividerLine;
        private System.Windows.Forms.Label linesCaption;
        private System.Windows.Forms.FlowLayoutPanel linesPanel;
        private Guna.UI2.WinForms.Guna2Panel bannerPanel;
        private System.Windows.Forms.Label bannerLabel;
    }
}