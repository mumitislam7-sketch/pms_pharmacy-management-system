namespace PharmacyApp.UI
{
    partial class ShopPage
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
            this.greetingLabel = new System.Windows.Forms.Label();
            this.subtitleLabel = new System.Windows.Forms.Label();
            this.searchBox = new Guna.UI2.WinForms.Guna2TextBox();
            this.chipPanel = new System.Windows.Forms.FlowLayoutPanel();
            this.flow = new System.Windows.Forms.FlowLayoutPanel();
            this.emptyLabel = new System.Windows.Forms.Label();
            this.loadingLabel = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // greetingLabel
            // 
            this.greetingLabel.AutoSize = true;
            this.greetingLabel.BackColor = System.Drawing.Color.Transparent;
            this.greetingLabel.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.greetingLabel.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.greetingLabel.Location = new System.Drawing.Point(0, 0);
            this.greetingLabel.Name = "greetingLabel";
            this.greetingLabel.Size = new System.Drawing.Size(250, 37);
            this.greetingLabel.TabIndex = 0;
            this.greetingLabel.Text = "Good evening, Rahim";
            // 
            // subtitleLabel
            // 
            this.subtitleLabel.AutoSize = true;
            this.subtitleLabel.BackColor = System.Drawing.Color.Transparent;
            this.subtitleLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.subtitleLabel.Location = new System.Drawing.Point(2, 42);
            this.subtitleLabel.Name = "subtitleLabel";
            this.subtitleLabel.Size = new System.Drawing.Size(380, 19);
            this.subtitleLabel.TabIndex = 1;
            this.subtitleLabel.Text = "Find what you need. Prescription medicines are marked Rx.";
            // 
            // searchBox
            // 
            this.searchBox.BorderColor = System.Drawing.Color.FromArgb(229, 222, 240);
            this.searchBox.BorderRadius = 12;
            this.searchBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.searchBox.DefaultText = "";
            this.searchBox.FillColor = System.Drawing.Color.White;
            this.searchBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(139, 95, 191);
            this.searchBox.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.searchBox.ForeColor = System.Drawing.Color.FromArgb(30, 41, 59);
            this.searchBox.Location = new System.Drawing.Point(0, 84);
            this.searchBox.Name = "searchBox";
            this.searchBox.PlaceholderForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.searchBox.PlaceholderText = "Search medicines...";
            this.searchBox.SelectedText = "";
            this.searchBox.Size = new System.Drawing.Size(340, 46);
            this.searchBox.TabIndex = 2;
            this.searchBox.TextChanged += new System.EventHandler(this.searchBox_TextChanged);
            // 
            // chipPanel
            // 
            this.chipPanel.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.chipPanel.BackColor = System.Drawing.Color.Transparent;
            this.chipPanel.Location = new System.Drawing.Point(360, 90);
            this.chipPanel.Name = "chipPanel";
            this.chipPanel.Size = new System.Drawing.Size(608, 40);
            this.chipPanel.TabIndex = 3;
            this.chipPanel.WrapContents = false;
            // 
            // flow
            // 
            this.flow.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flow.AutoScroll = true;
            this.flow.BackColor = System.Drawing.Color.Transparent;
            this.flow.Location = new System.Drawing.Point(0, 150);
            this.flow.Name = "flow";
            this.flow.Size = new System.Drawing.Size(968, 520);
            this.flow.TabIndex = 4;
            // 
            // emptyLabel
            // 
            this.emptyLabel.AutoSize = true;
            this.emptyLabel.BackColor = System.Drawing.Color.Transparent;
            this.emptyLabel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.emptyLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.emptyLabel.Location = new System.Drawing.Point(330, 320);
            this.emptyLabel.Name = "emptyLabel";
            this.emptyLabel.Size = new System.Drawing.Size(250, 20);
            this.emptyLabel.TabIndex = 5;
            this.emptyLabel.Text = "No medicine matches your search.";
            this.emptyLabel.Visible = false;
            // 
            // loadingLabel
            // 
            this.loadingLabel.AutoSize = true;
            this.loadingLabel.BackColor = System.Drawing.Color.Transparent;
            this.loadingLabel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.loadingLabel.ForeColor = System.Drawing.Color.FromArgb(100, 116, 139);
            this.loadingLabel.Location = new System.Drawing.Point(380, 320);
            this.loadingLabel.Name = "loadingLabel";
            this.loadingLabel.Size = new System.Drawing.Size(160, 20);
            this.loadingLabel.TabIndex = 6;
            this.loadingLabel.Text = "Loading medicines...";
            this.loadingLabel.Visible = false;
            // 
            // ShopPage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.loadingLabel);
            this.Controls.Add(this.emptyLabel);
            this.Controls.Add(this.flow);
            this.Controls.Add(this.chipPanel);
            this.Controls.Add(this.searchBox);
            this.Controls.Add(this.subtitleLabel);
            this.Controls.Add(this.greetingLabel);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "ShopPage";
            this.Size = new System.Drawing.Size(968, 670);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label greetingLabel;
        private System.Windows.Forms.Label subtitleLabel;
        private Guna.UI2.WinForms.Guna2TextBox searchBox;
        private System.Windows.Forms.FlowLayoutPanel chipPanel;
        private System.Windows.Forms.FlowLayoutPanel flow;
        private System.Windows.Forms.Label emptyLabel;
        private System.Windows.Forms.Label loadingLabel;
    }
}