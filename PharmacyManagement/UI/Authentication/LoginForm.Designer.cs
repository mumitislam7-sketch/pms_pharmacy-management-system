namespace PharmacyApp.UI
{
    partial class LoginForm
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
            this.leftPanel = new Guna.UI2.WinForms.Guna2GradientPanel();
            this.logoTile = new Guna.UI2.WinForms.Guna2Panel();
            this.titleLabel = new System.Windows.Forms.Label();
            this.taglineLabel = new System.Windows.Forms.Label();
            this.rightPanel = new System.Windows.Forms.Panel();
            this.loginCard = new Guna.UI2.WinForms.Guna2Panel();
            this.welcomeLabel = new System.Windows.Forms.Label();
            this.subLabel = new System.Windows.Forms.Label();
            this.usernameCaption = new System.Windows.Forms.Label();
            this.usernameBox = new Guna.UI2.WinForms.Guna2TextBox();
            this.passwordCaption = new System.Windows.Forms.Label();
            this.passwordBox = new Guna.UI2.WinForms.Guna2TextBox();
            this.errorPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.errorLabel = new System.Windows.Forms.Label();
            this.signInButton = new Guna.UI2.WinForms.Guna2Button();
            this.newHereLabel = new System.Windows.Forms.Label();
            this.registerLabel = new System.Windows.Forms.Label();
            this.roleCaption = new System.Windows.Forms.Label();
            this.roleBox = new System.Windows.Forms.ComboBox();
            this.leftPanel.SuspendLayout();
            this.rightPanel.SuspendLayout();
            this.loginCard.SuspendLayout();
            this.errorPanel.SuspendLayout();
            this.SuspendLayout();
            // 
            // leftPanel
            // 
            this.leftPanel.Controls.Add(this.logoTile);
            this.leftPanel.Controls.Add(this.titleLabel);
            this.leftPanel.Controls.Add(this.taglineLabel);
            this.leftPanel.Dock = System.Windows.Forms.DockStyle.Left;
            this.leftPanel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(167)))), ((int)(((byte)(139)))), ((int)(((byte)(250)))));
            this.leftPanel.FillColor2 = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(255)))));
            this.leftPanel.Location = new System.Drawing.Point(0, 0);
            this.leftPanel.Name = "leftPanel";
            this.leftPanel.Size = new System.Drawing.Size(520, 640);
            this.leftPanel.TabIndex = 1;
            this.leftPanel.Paint += new System.Windows.Forms.PaintEventHandler(this.leftPanel_Paint);
            // 
            // logoTile
            // 
            this.logoTile.BackColor = System.Drawing.Color.Transparent;
            this.logoTile.BorderRadius = 20;
            this.logoTile.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))), ((int)(((byte)(255)))));
            this.logoTile.Location = new System.Drawing.Point(56, 190);
            this.logoTile.Name = "logoTile";
            this.logoTile.Size = new System.Drawing.Size(64, 64);
            this.logoTile.TabIndex = 0;
            // 
            // titleLabel
            // 
            this.titleLabel.AutoSize = true;
            this.titleLabel.BackColor = System.Drawing.Color.Transparent;
            this.titleLabel.Font = new System.Drawing.Font("Segoe UI", 32F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.titleLabel.ForeColor = System.Drawing.Color.White;
            this.titleLabel.Location = new System.Drawing.Point(52, 270);
            this.titleLabel.Name = "titleLabel";
            this.titleLabel.Size = new System.Drawing.Size(337, 72);
            this.titleLabel.TabIndex = 1;
            this.titleLabel.Text = "PharmaCare";
            // 
            // taglineLabel
            // 
            this.taglineLabel.AutoSize = true;
            this.taglineLabel.BackColor = System.Drawing.Color.Transparent;
            this.taglineLabel.Font = new System.Drawing.Font("Segoe UI", 13.8F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.taglineLabel.ForeColor = System.Drawing.Color.White;
            this.taglineLabel.Location = new System.Drawing.Point(58, 342);
            this.taglineLabel.MaximumSize = new System.Drawing.Size(360, 0);
            this.taglineLabel.Name = "taglineLabel";
            this.taglineLabel.Size = new System.Drawing.Size(358, 62);
            this.taglineLabel.TabIndex = 2;
            this.taglineLabel.Text = "Your Number 1 trusted Pharmacy Care";
            // 
            // rightPanel
            // 
            this.rightPanel.BackColor = System.Drawing.Color.LavenderBlush;
            this.rightPanel.Controls.Add(this.loginCard);
            this.rightPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rightPanel.Location = new System.Drawing.Point(520, 0);
            this.rightPanel.Name = "rightPanel";
            this.rightPanel.Size = new System.Drawing.Size(480, 640);
            this.rightPanel.TabIndex = 0;
            // 
            // loginCard
            // 
            this.loginCard.BackColor = System.Drawing.Color.Transparent;
            this.loginCard.BorderRadius = 16;
            this.loginCard.Controls.Add(this.welcomeLabel);
            this.loginCard.Controls.Add(this.subLabel);
            this.loginCard.Controls.Add(this.usernameCaption);
            this.loginCard.Controls.Add(this.usernameBox);
            this.loginCard.Controls.Add(this.passwordCaption);
            this.loginCard.Controls.Add(this.passwordBox);
            this.loginCard.Controls.Add(this.errorPanel);
            this.loginCard.Controls.Add(this.signInButton);
            this.loginCard.Controls.Add(this.newHereLabel);
            this.loginCard.Controls.Add(this.registerLabel);
            this.loginCard.Controls.Add(this.roleCaption);
            this.loginCard.Controls.Add(this.roleBox);
            this.loginCard.FillColor = System.Drawing.Color.White;
            this.loginCard.Location = new System.Drawing.Point(40, 55);
            this.loginCard.Name = "loginCard";
            this.loginCard.ShadowDecoration.Enabled = true;
            this.loginCard.Size = new System.Drawing.Size(400, 535);
            this.loginCard.TabIndex = 0;
            // 
            // welcomeLabel
            // 
            this.welcomeLabel.AutoSize = true;
            this.welcomeLabel.BackColor = System.Drawing.Color.Transparent;
            this.welcomeLabel.Font = new System.Drawing.Font("Segoe UI", 22F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Underline))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.welcomeLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.welcomeLabel.Location = new System.Drawing.Point(92, 15);
            this.welcomeLabel.Name = "welcomeLabel";
            this.welcomeLabel.Size = new System.Drawing.Size(276, 50);
            this.welcomeLabel.TabIndex = 0;
            this.welcomeLabel.Text = "Welcome back";
            // 
            // subLabel
            // 
            this.subLabel.AutoSize = true;
            this.subLabel.BackColor = System.Drawing.Color.Transparent;
            this.subLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.subLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.subLabel.Location = new System.Drawing.Point(132, 65);
            this.subLabel.Name = "subLabel";
            this.subLabel.Size = new System.Drawing.Size(155, 23);
            this.subLabel.TabIndex = 1;
            this.subLabel.Text = "Sign in to continue";
            this.subLabel.Click += new System.EventHandler(this.subLabel_Click);
            // 
            // usernameCaption
            // 
            this.usernameCaption.AutoSize = true;
            this.usernameCaption.BackColor = System.Drawing.Color.Transparent;
            this.usernameCaption.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.usernameCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.usernameCaption.Location = new System.Drawing.Point(32, 190);
            this.usernameCaption.Name = "usernameCaption";
            this.usernameCaption.Size = new System.Drawing.Size(84, 19);
            this.usernameCaption.TabIndex = 2;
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
            this.usernameBox.Location = new System.Drawing.Point(35, 215);
            this.usernameBox.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.usernameBox.Name = "usernameBox";
            this.usernameBox.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.usernameBox.PlaceholderText = "Enter your username";
            this.usernameBox.SelectedText = "";
            this.usernameBox.Size = new System.Drawing.Size(340, 46);
            this.usernameBox.TabIndex = 3;
            // 
            // passwordCaption
            // 
            this.passwordCaption.AutoSize = true;
            this.passwordCaption.BackColor = System.Drawing.Color.Transparent;
            this.passwordCaption.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.passwordCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.passwordCaption.Location = new System.Drawing.Point(32, 273);
            this.passwordCaption.Name = "passwordCaption";
            this.passwordCaption.Size = new System.Drawing.Size(87, 19);
            this.passwordCaption.TabIndex = 4;
            this.passwordCaption.Text = "PASSWORD";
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
            this.passwordBox.Location = new System.Drawing.Point(30, 295);
            this.passwordBox.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            this.passwordBox.Name = "passwordBox";
            this.passwordBox.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.passwordBox.PlaceholderText = "Enter your password";
            this.passwordBox.SelectedText = "";
            this.passwordBox.Size = new System.Drawing.Size(340, 46);
            this.passwordBox.TabIndex = 5;
            this.passwordBox.UseSystemPasswordChar = true;
            // 
            // errorPanel
            // 
            this.errorPanel.BorderRadius = 10;
            this.errorPanel.Controls.Add(this.errorLabel);
            this.errorPanel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(254)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.errorPanel.Location = new System.Drawing.Point(30, 355);
            this.errorPanel.Name = "errorPanel";
            this.errorPanel.Size = new System.Drawing.Size(340, 44);
            this.errorPanel.TabIndex = 6;
            // 
            // errorLabel
            // 
            this.errorLabel.AutoSize = true;
            this.errorLabel.BackColor = System.Drawing.Color.Transparent;
            this.errorLabel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.errorLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(185)))), ((int)(((byte)(28)))), ((int)(((byte)(28)))));
            this.errorLabel.Location = new System.Drawing.Point(12, 12);
            this.errorLabel.MaximumSize = new System.Drawing.Size(316, 0);
            this.errorLabel.Name = "errorLabel";
            this.errorLabel.Size = new System.Drawing.Size(180, 20);
            this.errorLabel.TabIndex = 0;
            this.errorLabel.Text = "Error message shows here";
            // 
            // signInButton
            // 
            this.signInButton.Animated = true;
            this.signInButton.BorderRadius = 12;
            this.signInButton.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(95)))), ((int)(((byte)(191)))));
            this.signInButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.signInButton.ForeColor = System.Drawing.Color.White;
            this.signInButton.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(63)))), ((int)(((byte)(160)))));
            this.signInButton.Location = new System.Drawing.Point(79, 405);
            this.signInButton.Name = "signInButton";
            this.signInButton.Size = new System.Drawing.Size(234, 38);
            this.signInButton.TabIndex = 7;
            this.signInButton.Text = "Sign in";
            this.signInButton.Click += new System.EventHandler(this.signInButton_Click);
            // 
            // newHereLabel
            // 
            this.newHereLabel.AutoSize = true;
            this.newHereLabel.BackColor = System.Drawing.Color.Transparent;
            this.newHereLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.newHereLabel.Location = new System.Drawing.Point(153, 466);
            this.newHereLabel.Name = "newHereLabel";
            this.newHereLabel.Size = new System.Drawing.Size(91, 23);
            this.newHereLabel.TabIndex = 8;
            this.newHereLabel.Text = "New here?";
            // 
            // registerLabel
            // 
            this.registerLabel.AutoSize = true;
            this.registerLabel.BackColor = System.Drawing.Color.Transparent;
            this.registerLabel.Cursor = System.Windows.Forms.Cursors.Hand;
            this.registerLabel.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.registerLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(63)))), ((int)(((byte)(160)))));
            this.registerLabel.Location = new System.Drawing.Point(127, 485);
            this.registerLabel.Name = "registerLabel";
            this.registerLabel.Size = new System.Drawing.Size(153, 23);
            this.registerLabel.TabIndex = 9;
            this.registerLabel.Text = "Create an account";
            this.registerLabel.Click += new System.EventHandler(this.registerLabel_Click);
            // 
            // roleCaption
            // 
            this.roleCaption.AutoSize = true;
            this.roleCaption.Font = new System.Drawing.Font("Segoe UI", 8F, System.Drawing.FontStyle.Bold);
            this.roleCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.roleCaption.Location = new System.Drawing.Point(32, 101);
            this.roleCaption.Name = "roleCaption";
            this.roleCaption.Size = new System.Drawing.Size(77, 19);
            this.roleCaption.TabIndex = 10;
            this.roleCaption.Text = "Login role";
            // 
            // roleBox
            // 
            this.roleBox.BackColor = System.Drawing.Color.White;
            this.roleBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.roleBox.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.roleBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.roleBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.roleBox.Items.AddRange(new object[] {
            "Customer",
            "Pharmacist",
            "Admin"});
            this.roleBox.Location = new System.Drawing.Point(35, 120);
            this.roleBox.Name = "roleBox";
            this.roleBox.Size = new System.Drawing.Size(340, 31);
            this.roleBox.TabIndex = 11;
            // 
            // LoginForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(247)))), ((int)(((byte)(253)))));
            this.ClientSize = new System.Drawing.Size(1000, 640);
            this.Controls.Add(this.rightPanel);
            this.Controls.Add(this.leftPanel);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "LoginForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "PharmaCare";
            this.leftPanel.ResumeLayout(false);
            this.leftPanel.PerformLayout();
            this.rightPanel.ResumeLayout(false);
            this.loginCard.ResumeLayout(false);
            this.loginCard.PerformLayout();
            this.errorPanel.ResumeLayout(false);
            this.errorPanel.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Label roleCaption;
        private System.Windows.Forms.ComboBox roleBox;
        private Guna.UI2.WinForms.Guna2GradientPanel leftPanel;
        private Guna.UI2.WinForms.Guna2Panel logoTile;
        private System.Windows.Forms.Label titleLabel;
        private System.Windows.Forms.Label taglineLabel;
        private System.Windows.Forms.Panel rightPanel;
        private Guna.UI2.WinForms.Guna2Panel loginCard;
        private System.Windows.Forms.Label welcomeLabel;
        private System.Windows.Forms.Label subLabel;
        private System.Windows.Forms.Label usernameCaption;
        private Guna.UI2.WinForms.Guna2TextBox usernameBox;
        private System.Windows.Forms.Label passwordCaption;
        private Guna.UI2.WinForms.Guna2TextBox passwordBox;
        private Guna.UI2.WinForms.Guna2Panel errorPanel;
        private System.Windows.Forms.Label errorLabel;
        private Guna.UI2.WinForms.Guna2Button signInButton;
        private System.Windows.Forms.Label newHereLabel;
        private System.Windows.Forms.Label registerLabel;
    }
}