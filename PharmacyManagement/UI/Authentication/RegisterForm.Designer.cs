namespace PharmacyApp.UI
{
    partial class RegisterForm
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
            this.topBand = new Guna.UI2.WinForms.Guna2GradientPanel();
            this.bandLabel = new System.Windows.Forms.Label();
            this.fullNameCaption = new System.Windows.Forms.Label();
            this.fullNameBox = new Guna.UI2.WinForms.Guna2TextBox();
            this.usernameCaption = new System.Windows.Forms.Label();
            this.usernameBox = new Guna.UI2.WinForms.Guna2TextBox();
            this.passwordCaption = new System.Windows.Forms.Label();
            this.passwordBox = new Guna.UI2.WinForms.Guna2TextBox();
            this.confirmCaption = new System.Windows.Forms.Label();
            this.confirmBox = new Guna.UI2.WinForms.Guna2TextBox();
            this.hintLabel = new System.Windows.Forms.Label();
            this.createButton = new Guna.UI2.WinForms.Guna2Button();
            this.backButton = new Guna.UI2.WinForms.Guna2Button();
            this.topBand.SuspendLayout();
            this.SuspendLayout();
            // 
            // topBand
            // 
            this.topBand.Controls.Add(this.bandLabel);
            this.topBand.Dock = System.Windows.Forms.DockStyle.Top;
            this.topBand.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(196)))), ((int)(((byte)(181)))), ((int)(((byte)(253)))));
            this.topBand.FillColor2 = System.Drawing.Color.White;
            this.topBand.GradientMode = System.Drawing.Drawing2D.LinearGradientMode.Vertical;
            this.topBand.Location = new System.Drawing.Point(0, 0);
            this.topBand.Name = "topBand";
            this.topBand.Size = new System.Drawing.Size(440, 84);
            this.topBand.TabIndex = 0;
            // 
            // bandLabel
            // 
            this.bandLabel.AutoSize = true;
            this.bandLabel.BackColor = System.Drawing.Color.Transparent;
            this.bandLabel.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.bandLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(76)))), ((int)(((byte)(29)))), ((int)(((byte)(149)))));
            this.bandLabel.Location = new System.Drawing.Point(64, 25);
            this.bandLabel.Name = "bandLabel";
            this.bandLabel.Size = new System.Drawing.Size(326, 38);
            this.bandLabel.TabIndex = 0;
            this.bandLabel.Text = "Create your own account";
            // 
            // fullNameCaption
            // 
            this.fullNameCaption.AutoSize = true;
            this.fullNameCaption.BackColor = System.Drawing.Color.Transparent;
            this.fullNameCaption.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fullNameCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.fullNameCaption.Location = new System.Drawing.Point(12, 115);
            this.fullNameCaption.Name = "fullNameCaption";
            this.fullNameCaption.Size = new System.Drawing.Size(85, 19);
            this.fullNameCaption.TabIndex = 1;
            this.fullNameCaption.Text = "FULL NAME";
            this.fullNameCaption.Click += new System.EventHandler(this.fullNameCaption_Click);
            // 
            // fullNameBox
            // 
            this.fullNameBox.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(222)))), ((int)(((byte)(240)))));
            this.fullNameBox.BorderRadius = 12;
            this.fullNameBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.fullNameBox.DefaultText = "";
            this.fullNameBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(95)))), ((int)(((byte)(191)))));
            this.fullNameBox.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.fullNameBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.fullNameBox.Location = new System.Drawing.Point(88, 101);
            this.fullNameBox.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.fullNameBox.Name = "fullNameBox";
            this.fullNameBox.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.fullNameBox.PlaceholderText = "Enter full name";
            this.fullNameBox.SelectedText = "";
            this.fullNameBox.Size = new System.Drawing.Size(340, 46);
            this.fullNameBox.TabIndex = 2;
            // 
            // usernameCaption
            // 
            this.usernameCaption.AutoSize = true;
            this.usernameCaption.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.usernameCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.usernameCaption.Location = new System.Drawing.Point(12, 194);
            this.usernameCaption.Name = "usernameCaption";
            this.usernameCaption.Size = new System.Drawing.Size(84, 19);
            this.usernameCaption.TabIndex = 3;
            this.usernameCaption.Text = "USERNAME";
            // 
            // usernameBox
            // 
            this.usernameBox.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(222)))), ((int)(((byte)(240)))));
            this.usernameBox.BorderRadius = 12;
            this.usernameBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.usernameBox.DefaultText = "";
            this.usernameBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(95)))), ((int)(((byte)(191)))));
            this.usernameBox.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.usernameBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.usernameBox.Location = new System.Drawing.Point(86, 181);
            this.usernameBox.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.usernameBox.Name = "usernameBox";
            this.usernameBox.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.usernameBox.PlaceholderText = "Username";
            this.usernameBox.SelectedText = "";
            this.usernameBox.Size = new System.Drawing.Size(340, 46);
            this.usernameBox.TabIndex = 4;
            // 
            // passwordCaption
            // 
            this.passwordCaption.AutoSize = true;
            this.passwordCaption.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.passwordCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.passwordCaption.Location = new System.Drawing.Point(203, 244);
            this.passwordCaption.Name = "passwordCaption";
            this.passwordCaption.Size = new System.Drawing.Size(87, 19);
            this.passwordCaption.TabIndex = 5;
            this.passwordCaption.Text = "PASSWORD";
            this.passwordCaption.Click += new System.EventHandler(this.passwordCaption_Click);
            // 
            // passwordBox
            // 
            this.passwordBox.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(222)))), ((int)(((byte)(240)))));
            this.passwordBox.BorderRadius = 12;
            this.passwordBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.passwordBox.DefaultText = "";
            this.passwordBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(95)))), ((int)(((byte)(191)))));
            this.passwordBox.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.passwordBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.passwordBox.Location = new System.Drawing.Point(86, 275);
            this.passwordBox.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.passwordBox.Name = "passwordBox";
            this.passwordBox.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.passwordBox.PlaceholderText = "Password (at least 6 characters)";
            this.passwordBox.SelectedText = "";
            this.passwordBox.Size = new System.Drawing.Size(304, 46);
            this.passwordBox.TabIndex = 6;
            this.passwordBox.UseSystemPasswordChar = true;
            // 
            // confirmCaption
            // 
            this.confirmCaption.AutoSize = true;
            this.confirmCaption.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.confirmCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.confirmCaption.Location = new System.Drawing.Point(180, 338);
            this.confirmCaption.Name = "confirmCaption";
            this.confirmCaption.Size = new System.Drawing.Size(155, 19);
            this.confirmCaption.TabIndex = 7;
            this.confirmCaption.Text = "CONFIRM PASSWORD";
            // 
            // confirmBox
            // 
            this.confirmBox.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(222)))), ((int)(((byte)(240)))));
            this.confirmBox.BorderRadius = 12;
            this.confirmBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.confirmBox.DefaultText = "";
            this.confirmBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(95)))), ((int)(((byte)(191)))));
            this.confirmBox.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.confirmBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.confirmBox.Location = new System.Drawing.Point(88, 363);
            this.confirmBox.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.confirmBox.Name = "confirmBox";
            this.confirmBox.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.confirmBox.PlaceholderText = "Confirm password";
            this.confirmBox.SelectedText = "";
            this.confirmBox.Size = new System.Drawing.Size(304, 46);
            this.confirmBox.TabIndex = 8;
            this.confirmBox.UseSystemPasswordChar = true;
            this.confirmBox.TextChanged += new System.EventHandler(this.confirmBox_TextChanged);
            // 
            // hintLabel
            // 
            this.hintLabel.AutoSize = true;
            this.hintLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.hintLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.hintLabel.Location = new System.Drawing.Point(131, 423);
            this.hintLabel.MaximumSize = new System.Drawing.Size(340, 0);
            this.hintLabel.Name = "hintLabel";
            this.hintLabel.Size = new System.Drawing.Size(215, 20);
            this.hintLabel.TabIndex = 9;
            this.hintLabel.Text = "Validation message shows here";
            // 
            // createButton
            // 
            this.createButton.Animated = true;
            this.createButton.BackColor = System.Drawing.Color.Transparent;
            this.createButton.BorderRadius = 12;
            this.createButton.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(95)))), ((int)(((byte)(191)))));
            this.createButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.createButton.ForeColor = System.Drawing.Color.White;
            this.createButton.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(63)))), ((int)(((byte)(160)))));
            this.createButton.Location = new System.Drawing.Point(50, 470);
            this.createButton.Name = "createButton";
            this.createButton.Size = new System.Drawing.Size(340, 48);
            this.createButton.TabIndex = 10;
            this.createButton.Text = "Create account";
            this.createButton.Click += new System.EventHandler(this.createButton_Click);
            // 
            // backButton
            // 
            this.backButton.Animated = true;
            this.backButton.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(95)))), ((int)(((byte)(191)))));
            this.backButton.BorderRadius = 12;
            this.backButton.BorderThickness = 1;
            this.backButton.FillColor = System.Drawing.Color.White;
            this.backButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.backButton.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(63)))), ((int)(((byte)(160)))));
            this.backButton.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(228)))), ((int)(((byte)(247)))));
            this.backButton.Location = new System.Drawing.Point(50, 528);
            this.backButton.Name = "backButton";
            this.backButton.Size = new System.Drawing.Size(340, 40);
            this.backButton.TabIndex = 11;
            this.backButton.Text = "Back to sign in";
            this.backButton.Click += new System.EventHandler(this.backButton_Click);
            // 
            // RegisterForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(440, 600);
            this.Controls.Add(this.backButton);
            this.Controls.Add(this.createButton);
            this.Controls.Add(this.hintLabel);
            this.Controls.Add(this.confirmBox);
            this.Controls.Add(this.confirmCaption);
            this.Controls.Add(this.passwordBox);
            this.Controls.Add(this.passwordCaption);
            this.Controls.Add(this.usernameBox);
            this.Controls.Add(this.usernameCaption);
            this.Controls.Add(this.fullNameBox);
            this.Controls.Add(this.fullNameCaption);
            this.Controls.Add(this.topBand);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "RegisterForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Create account";
            this.topBand.ResumeLayout(false);
            this.topBand.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Guna.UI2.WinForms.Guna2GradientPanel topBand;
        private System.Windows.Forms.Label bandLabel;
        private System.Windows.Forms.Label fullNameCaption;
        private Guna.UI2.WinForms.Guna2TextBox fullNameBox;
        private System.Windows.Forms.Label usernameCaption;
        private Guna.UI2.WinForms.Guna2TextBox usernameBox;
        private System.Windows.Forms.Label passwordCaption;
        private Guna.UI2.WinForms.Guna2TextBox passwordBox;
        private System.Windows.Forms.Label confirmCaption;
        private Guna.UI2.WinForms.Guna2TextBox confirmBox;
        private System.Windows.Forms.Label hintLabel;
        private Guna.UI2.WinForms.Guna2Button createButton;
        private Guna.UI2.WinForms.Guna2Button backButton;
    }
}