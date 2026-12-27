namespace PharmacyApp.UI
{
    partial class MedicineCard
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
            this.card = new Guna.UI2.WinForms.Guna2Panel();
            this.addButton = new Guna.UI2.WinForms.Guna2Button();
            this.stockPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.stockLabel = new System.Windows.Forms.Label();
            this.priceLabel = new System.Windows.Forms.Label();
            this.categoryLabel = new System.Windows.Forms.Label();
            this.nameLabel = new System.Windows.Forms.Label();
            this.tile = new Guna.UI2.WinForms.Guna2Panel();
            this.rxPanel = new Guna.UI2.WinForms.Guna2Panel();
            this.rxLabel = new System.Windows.Forms.Label();
            this.iconBox = new System.Windows.Forms.PictureBox();
            this.card.SuspendLayout();
            this.stockPanel.SuspendLayout();
            this.tile.SuspendLayout();
            this.rxPanel.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.iconBox)).BeginInit();
            this.SuspendLayout();
            // 
            // card
            // 
            this.card.BackColor = System.Drawing.Color.Transparent;
            this.card.BorderRadius = 18;
            this.card.Controls.Add(this.addButton);
            this.card.Controls.Add(this.stockPanel);
            this.card.Controls.Add(this.priceLabel);
            this.card.Controls.Add(this.categoryLabel);
            this.card.Controls.Add(this.nameLabel);
            this.card.Controls.Add(this.tile);
            this.card.FillColor = System.Drawing.Color.White;
            this.card.Location = new System.Drawing.Point(8, 8);
            this.card.Name = "card";
            this.card.ShadowDecoration.Enabled = true;
            this.card.Size = new System.Drawing.Size(230, 270);
            this.card.TabIndex = 0;
            // 
            // addButton
            // 
            this.addButton.Animated = true;
            this.addButton.BorderRadius = 12;
            this.addButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(229)))), ((int)(((byte)(222)))), ((int)(((byte)(240)))));
            this.addButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(131)))), ((int)(((byte)(153)))));
            this.addButton.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(95)))), ((int)(((byte)(191)))));
            this.addButton.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.addButton.ForeColor = System.Drawing.Color.White;
            this.addButton.HoverState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(63)))), ((int)(((byte)(160)))));
            this.addButton.Location = new System.Drawing.Point(14, 216);
            this.addButton.Name = "addButton";
            this.addButton.Size = new System.Drawing.Size(202, 40);
            this.addButton.TabIndex = 5;
            this.addButton.Text = "+  Add to cart";
            this.addButton.Click += new System.EventHandler(this.addButton_Click);
            // 
            // stockPanel
            // 
            this.stockPanel.BackColor = System.Drawing.Color.Transparent;
            this.stockPanel.BorderRadius = 12;
            this.stockPanel.Controls.Add(this.stockLabel);
            this.stockPanel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(252)))), ((int)(((byte)(231)))));
            this.stockPanel.Location = new System.Drawing.Point(120, 170);
            this.stockPanel.Name = "stockPanel";
            this.stockPanel.Size = new System.Drawing.Size(96, 24);
            this.stockPanel.TabIndex = 4;
            // 
            // stockLabel
            // 
            this.stockLabel.BackColor = System.Drawing.Color.Transparent;
            this.stockLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.stockLabel.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.stockLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(22)))), ((int)(((byte)(101)))), ((int)(((byte)(52)))));
            this.stockLabel.Location = new System.Drawing.Point(0, 0);
            this.stockLabel.Name = "stockLabel";
            this.stockLabel.Size = new System.Drawing.Size(96, 24);
            this.stockLabel.TabIndex = 0;
            this.stockLabel.Text = "In stock";
            this.stockLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // priceLabel
            // 
            this.priceLabel.AutoSize = true;
            this.priceLabel.BackColor = System.Drawing.Color.Transparent;
            this.priceLabel.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.priceLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(107)))), ((int)(((byte)(63)))), ((int)(((byte)(160)))));
            this.priceLabel.Location = new System.Drawing.Point(14, 170);
            this.priceLabel.Name = "priceLabel";
            this.priceLabel.Size = new System.Drawing.Size(77, 25);
            this.priceLabel.TabIndex = 3;
            this.priceLabel.Text = "Tk 0.00";
            // 
            // categoryLabel
            // 
            this.categoryLabel.BackColor = System.Drawing.Color.Transparent;
            this.categoryLabel.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.categoryLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(116)))), ((int)(((byte)(139)))));
            this.categoryLabel.Location = new System.Drawing.Point(14, 140);
            this.categoryLabel.Name = "categoryLabel";
            this.categoryLabel.Size = new System.Drawing.Size(202, 18);
            this.categoryLabel.TabIndex = 2;
            this.categoryLabel.Text = "Category";
            // 
            // nameLabel
            // 
            this.nameLabel.AutoEllipsis = true;
            this.nameLabel.BackColor = System.Drawing.Color.Transparent;
            this.nameLabel.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.nameLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(41)))), ((int)(((byte)(59)))));
            this.nameLabel.Location = new System.Drawing.Point(14, 116);
            this.nameLabel.Name = "nameLabel";
            this.nameLabel.Size = new System.Drawing.Size(202, 22);
            this.nameLabel.TabIndex = 1;
            this.nameLabel.Text = "Medicine name";
            // 
            // tile
            // 
            this.tile.BackColor = System.Drawing.Color.Transparent;
            this.tile.BorderRadius = 14;
            this.tile.Controls.Add(this.rxPanel);
            this.tile.Controls.Add(this.iconBox);
            this.tile.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(237)))), ((int)(((byte)(228)))), ((int)(((byte)(247)))));
            this.tile.Location = new System.Drawing.Point(14, 14);
            this.tile.Name = "tile";
            this.tile.Size = new System.Drawing.Size(202, 90);
            this.tile.TabIndex = 0;
            // 
            // rxPanel
            // 
            this.rxPanel.BackColor = System.Drawing.Color.Transparent;
            this.rxPanel.BorderRadius = 11;
            this.rxPanel.Controls.Add(this.rxLabel);
            this.rxPanel.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(204)))), ((int)(((byte)(251)))), ((int)(((byte)(241)))));
            this.rxPanel.Location = new System.Drawing.Point(158, 8);
            this.rxPanel.Name = "rxPanel";
            this.rxPanel.Size = new System.Drawing.Size(36, 22);
            this.rxPanel.TabIndex = 1;
            this.rxPanel.Visible = false;
            // 
            // rxLabel
            // 
            this.rxLabel.BackColor = System.Drawing.Color.Transparent;
            this.rxLabel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rxLabel.Font = new System.Drawing.Font("Segoe UI", 8.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rxLabel.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(15)))), ((int)(((byte)(118)))), ((int)(((byte)(110)))));
            this.rxLabel.Location = new System.Drawing.Point(0, 0);
            this.rxLabel.Name = "rxLabel";
            this.rxLabel.Size = new System.Drawing.Size(36, 22);
            this.rxLabel.TabIndex = 0;
            this.rxLabel.Text = "Rx";
            this.rxLabel.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rxLabel.Visible = false;
            // 
            // iconBox
            // 
            this.iconBox.BackColor = System.Drawing.Color.Transparent;
            this.iconBox.Location = new System.Drawing.Point(81, 25);
            this.iconBox.Name = "iconBox";
            this.iconBox.Size = new System.Drawing.Size(40, 40);
            this.iconBox.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.iconBox.TabIndex = 0;
            this.iconBox.TabStop = false;
            // 
            // MedicineCard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.Transparent;
            this.Controls.Add(this.card);
            this.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Name = "MedicineCard";
            this.Size = new System.Drawing.Size(246, 286);
            this.card.ResumeLayout(false);
            this.card.PerformLayout();
            this.stockPanel.ResumeLayout(false);
            this.tile.ResumeLayout(false);
            this.rxPanel.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.iconBox)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private Guna.UI2.WinForms.Guna2Panel card;
        private Guna.UI2.WinForms.Guna2Panel tile;
        private System.Windows.Forms.PictureBox iconBox;
        private Guna.UI2.WinForms.Guna2Panel rxPanel;
        private System.Windows.Forms.Label rxLabel;
        private System.Windows.Forms.Label nameLabel;
        private System.Windows.Forms.Label categoryLabel;
        private System.Windows.Forms.Label priceLabel;
        private Guna.UI2.WinForms.Guna2Panel stockPanel;
        private System.Windows.Forms.Label stockLabel;
        private Guna.UI2.WinForms.Guna2Button addButton;
    }
}