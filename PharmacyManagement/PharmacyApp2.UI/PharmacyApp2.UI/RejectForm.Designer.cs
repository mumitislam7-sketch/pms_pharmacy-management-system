namespace PharmacyApp.UI
{
    partial class RejectForm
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
            this.headerLabel = new System.Windows.Forms.Label();
            this.subLabel = new System.Windows.Forms.Label();
            this.chip1 = new Guna.UI2.WinForms.Guna2Button();
            this.chip2 = new Guna.UI2.WinForms.Guna2Button();
            this.chip3 = new Guna.UI2.WinForms.Guna2Button();
            this.reasonCaption = new System.Windows.Forms.Label();
            this.reasonBox = new Guna.UI2.WinForms.Guna2TextBox();
            this.rejectButton = new Guna.UI2.WinForms.Guna2Button();
            this.cancelButton = new Guna.UI2.WinForms.Guna2Button();
            this.SuspendLayout();
            //
            // headerLabel
            //
            this.headerLabel.AutoSize = true;
            this.headerLabel.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.headerLabel.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.headerLabel.Location = new System.Drawing.Point(26, 20);
            this.headerLabel.Name = "headerLabel";
            this.headerLabel.Size = new System.Drawing.Size(230, 30);
            this.headerLabel.TabIndex = 0;
            this.headerLabel.Text = "Reject this request?";
            //
            // subLabel
            //
            this.subLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.subLabel.Location = new System.Drawing.Point(28, 54);
            this.subLabel.Name = "subLabel";
            this.subLabel.Size = new System.Drawing.Size(360, 22);
            this.subLabel.TabIndex = 1;
            this.subLabel.Text = "The customer will see the reason you give.";
            //
            // chip1
            //
            this.chip1.BorderRadius = 16;
            this.chip1.FillColor = System.Drawing.Color.FromArgb(237, 228, 247);
            this.chip1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chip1.ForeColor = System.Drawing.Color.FromArgb(107, 63, 160);
            this.chip1.Location = new System.Drawing.Point(30, 86);
            this.chip1.Name = "chip1";
            this.chip1.Size = new System.Drawing.Size(150, 34);
            this.chip1.TabIndex = 2;
            this.chip1.Text = "Prescription unclear";
            //
            // chip2
            //
            this.chip2.BorderRadius = 16;
            this.chip2.FillColor = System.Drawing.Color.FromArgb(237, 228, 247);
            this.chip2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chip2.ForeColor = System.Drawing.Color.FromArgb(107, 63, 160);
            this.chip2.Location = new System.Drawing.Point(188, 86);
            this.chip2.Name = "chip2";
            this.chip2.Size = new System.Drawing.Size(114, 34);
            this.chip2.TabIndex = 3;
            this.chip2.Text = "Out of stock";
            //
            // chip3
            //
            this.chip3.BorderRadius = 16;
            this.chip3.FillColor = System.Drawing.Color.FromArgb(237, 228, 247);
            this.chip3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.chip3.ForeColor = System.Drawing.Color.FromArgb(107, 63, 160);
            this.chip3.Location = new System.Drawing.Point(310, 86);
            this.chip3.Name = "chip3";
            this.chip3.Size = new System.Drawing.Size(76, 34);
            this.chip3.TabIndex = 4;
            this.chip3.Text = "Other";
            //
            // reasonCaption
            //
            this.reasonCaption.AutoSize = true;
            this.reasonCaption.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.reasonCaption.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.reasonCaption.Location = new System.Drawing.Point(28, 136);
            this.reasonCaption.Name = "reasonCaption";
            this.reasonCaption.Size = new System.Drawing.Size(52, 15);
            this.reasonCaption.TabIndex = 5;
            this.reasonCaption.Text = "REASON";
            //
            // reasonBox
            //
            this.reasonBox.BorderColor = System.Drawing.Color.FromArgb(229, 222, 240);
            this.reasonBox.BorderRadius = 12;
            this.reasonBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.reasonBox.DefaultText = "";
            this.reasonBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(139, 95, 191);
            this.reasonBox.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.reasonBox.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.reasonBox.Location = new System.Drawing.Point(30, 158);
            this.reasonBox.Multiline = true;
            this.reasonBox.Name = "reasonBox";
            this.reasonBox.PlaceholderForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.reasonBox.PlaceholderText = "Write the reason...";
            this.reasonBox.SelectedText = "";
            this.reasonBox.Size = new System.Drawing.Size(356, 110);
            this.reasonBox.TabIndex = 6;
            //
            // rejectButton
            //
            this.rejectButton.BorderRadius = 12;
            this.rejectButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(229, 222, 240);
            this.rejectButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(138, 131, 153);
            this.rejectButton.FillColor = System.Drawing.Color.FromArgb(220, 38, 38);
            this.rejectButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rejectButton.ForeColor = System.Drawing.Color.White;
            this.rejectButton.Location = new System.Drawing.Point(180, 296);
            this.rejectButton.Name = "rejectButton";
            this.rejectButton.Size = new System.Drawing.Size(206, 46);
            this.rejectButton.TabIndex = 7;
            this.rejectButton.Text = "Reject request";
            this.rejectButton.Click += new System.EventHandler(this.rejectButton_Click);
            //
            // cancelButton
            //
            this.cancelButton.BorderRadius = 12;
            this.cancelButton.FillColor = System.Drawing.Color.FromArgb(237, 228, 247);
            this.cancelButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cancelButton.ForeColor = System.Drawing.Color.FromArgb(107, 63, 160);
            this.cancelButton.Location = new System.Drawing.Point(30, 296);
            this.cancelButton.Name = "cancelButton";
            this.cancelButton.Size = new System.Drawing.Size(138, 46);
            this.cancelButton.TabIndex = 8;
            this.cancelButton.Text = "Cancel";
            this.cancelButton.Click += new System.EventHandler(this.cancelButton_Click);
            //
            // RejectForm
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(250, 247, 253);
            this.ClientSize = new System.Drawing.Size(416, 374);
            this.Controls.Add(this.cancelButton);
            this.Controls.Add(this.rejectButton);
            this.Controls.Add(this.reasonBox);
            this.Controls.Add(this.reasonCaption);
            this.Controls.Add(this.chip3);
            this.Controls.Add(this.chip2);
            this.Controls.Add(this.chip1);
            this.Controls.Add(this.subLabel);
            this.Controls.Add(this.headerLabel);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "RejectForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Reject request";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label headerLabel;
        private System.Windows.Forms.Label subLabel;
        private Guna.UI2.WinForms.Guna2Button chip1;
        private Guna.UI2.WinForms.Guna2Button chip2;
        private Guna.UI2.WinForms.Guna2Button chip3;
        private System.Windows.Forms.Label reasonCaption;
        private Guna.UI2.WinForms.Guna2TextBox reasonBox;
        private Guna.UI2.WinForms.Guna2Button rejectButton;
        private Guna.UI2.WinForms.Guna2Button cancelButton;
    }
}
