namespace PharmacyManagement.UI.Pharmacist.Pages
{
    partial class NewSalePage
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle7 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle8 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle9 = new System.Windows.Forms.DataGridViewCellStyle();
            this.newSaleTitleLabel = new Guna.UI2.WinForms.Guna2HtmlLabel();
            this.searchBox = new Guna.UI2.WinForms.Guna2TextBox();
            this.medicineBox = new Guna.UI2.WinForms.Guna2ComboBox();
            this.quantityBox = new Guna.UI2.WinForms.Guna2NumericUpDown();
            this.addButton = new Guna.UI2.WinForms.Guna2Button();
            this.saleGrid = new Guna.UI2.WinForms.Guna2DataGridView();
            this.walkInBox = new Guna.UI2.WinForms.Guna2TextBox();
            this.trackingBox = new Guna.UI2.WinForms.Guna2TextBox();
            this.completeSaleButton = new Guna.UI2.WinForms.Guna2Button();
            ((System.ComponentModel.ISupportInitialize)(this.quantityBox)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.saleGrid)).BeginInit();
            this.SuspendLayout();
            // 
            // newSaleTitleLabel
            // 
            this.newSaleTitleLabel.BackColor = System.Drawing.Color.Transparent;
            this.newSaleTitleLabel.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold);
            this.newSaleTitleLabel.Location = new System.Drawing.Point(24, 24);
            this.newSaleTitleLabel.Name = "newSaleTitleLabel";
            this.newSaleTitleLabel.Size = new System.Drawing.Size(126, 42);
            this.newSaleTitleLabel.TabIndex = 1;
            this.newSaleTitleLabel.Text = "New sale";
            // 
            // searchBox
            // 
            this.searchBox.BorderRadius = 10;
            this.searchBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.searchBox.DefaultText = "";
            this.searchBox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.searchBox.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.searchBox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.searchBox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.searchBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.searchBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.searchBox.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.searchBox.Location = new System.Drawing.Point(24, 90);
            this.searchBox.Name = "searchBox";
            this.searchBox.PlaceholderText = "Search medicine";
            this.searchBox.SelectedText = "";
            this.searchBox.Size = new System.Drawing.Size(400, 40);
            this.searchBox.TabIndex = 2;
            // 
            // medicineBox
            // 
            this.medicineBox.BackColor = System.Drawing.Color.Transparent;
            this.medicineBox.DrawMode = System.Windows.Forms.DrawMode.OwnerDrawFixed;
            this.medicineBox.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.medicineBox.FocusedColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.medicineBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.medicineBox.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.medicineBox.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(68)))), ((int)(((byte)(88)))), ((int)(((byte)(112)))));
            this.medicineBox.ItemHeight = 30;
            this.medicineBox.Location = new System.Drawing.Point(24, 145);
            this.medicineBox.Name = "medicineBox";
            this.medicineBox.Size = new System.Drawing.Size(400, 36);
            this.medicineBox.TabIndex = 3;
            // 
            // quantityBox
            // 
            this.quantityBox.BackColor = System.Drawing.Color.Transparent;
            this.quantityBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.quantityBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.quantityBox.Location = new System.Drawing.Point(440, 145);
            this.quantityBox.Name = "quantityBox";
            this.quantityBox.Size = new System.Drawing.Size(100, 36);
            this.quantityBox.TabIndex = 4;
            this.quantityBox.UpDownButtonFillColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(95)))), ((int)(((byte)(191)))));
            // 
            // addButton
            // 
            this.addButton.BorderRadius = 10;
            this.addButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.addButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.addButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.addButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.addButton.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(95)))), ((int)(((byte)(191)))));
            this.addButton.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.addButton.ForeColor = System.Drawing.Color.White;
            this.addButton.Location = new System.Drawing.Point(556, 145);
            this.addButton.Name = "addButton";
            this.addButton.Size = new System.Drawing.Size(110, 36);
            this.addButton.TabIndex = 5;
            this.addButton.Text = "Add";
            // 
            // saleGrid
            // 
            dataGridViewCellStyle7.BackColor = System.Drawing.Color.White;
            this.saleGrid.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle7;
            dataGridViewCellStyle8.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(100)))), ((int)(((byte)(88)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle8.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.471698F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle8.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle8.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.saleGrid.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle8;
            this.saleGrid.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle9.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle9.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.471698F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle9.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle9.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            dataGridViewCellStyle9.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(71)))), ((int)(((byte)(69)))), ((int)(((byte)(94)))));
            dataGridViewCellStyle9.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.saleGrid.DefaultCellStyle = dataGridViewCellStyle9;
            this.saleGrid.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(231)))), ((int)(((byte)(229)))), ((int)(((byte)(255)))));
            this.saleGrid.Location = new System.Drawing.Point(24, 200);
            this.saleGrid.Name = "saleGrid";
            this.saleGrid.RowHeadersVisible = false;
            this.saleGrid.RowHeadersWidth = 45;
            this.saleGrid.Size = new System.Drawing.Size(912, 250);
            this.saleGrid.TabIndex = 6;
            this.saleGrid.ThemeStyle.AlternatingRowsStyle.BackColor = System.Drawing.Color.White;
            this.saleGrid.ThemeStyle.HeaderStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.471698F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.saleGrid.ThemeStyle.HeaderStyle.HeaightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.saleGrid.ThemeStyle.HeaderStyle.Height = 4;
            this.saleGrid.ThemeStyle.RowsStyle.Font = new System.Drawing.Font("Microsoft Sans Serif", 7.471698F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.saleGrid.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.saleGrid_CellContentClick);
            // 
            // walkInBox
            // 
            this.walkInBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.walkInBox.DefaultText = "Walk-in name";
            this.walkInBox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.walkInBox.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.walkInBox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.walkInBox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.walkInBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.walkInBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.walkInBox.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.walkInBox.Location = new System.Drawing.Point(24, 470);
            this.walkInBox.Name = "walkInBox";
            this.walkInBox.PlaceholderText = "";
            this.walkInBox.SelectedText = "";
            this.walkInBox.Size = new System.Drawing.Size(300, 40);
            this.walkInBox.TabIndex = 7;
            // 
            // trackingBox
            // 
            this.trackingBox.BorderRadius = 10;
            this.trackingBox.Cursor = System.Windows.Forms.Cursors.IBeam;
            this.trackingBox.DefaultText = "Tracking number (Rx)";
            this.trackingBox.DisabledState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(208)))), ((int)(((byte)(208)))), ((int)(((byte)(208)))));
            this.trackingBox.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(226)))), ((int)(((byte)(226)))), ((int)(((byte)(226)))));
            this.trackingBox.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.trackingBox.DisabledState.PlaceholderForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(138)))), ((int)(((byte)(138)))), ((int)(((byte)(138)))));
            this.trackingBox.FocusedState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.trackingBox.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.trackingBox.HoverState.BorderColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(148)))), ((int)(((byte)(255)))));
            this.trackingBox.Location = new System.Drawing.Point(340, 470);
            this.trackingBox.Name = "trackingBox";
            this.trackingBox.PlaceholderText = "";
            this.trackingBox.SelectedText = "";
            this.trackingBox.Size = new System.Drawing.Size(300, 40);
            this.trackingBox.TabIndex = 9;
            // 
            // completeSaleButton
            // 
            this.completeSaleButton.BorderRadius = 10;
            this.completeSaleButton.DisabledState.BorderColor = System.Drawing.Color.DarkGray;
            this.completeSaleButton.DisabledState.CustomBorderColor = System.Drawing.Color.DarkGray;
            this.completeSaleButton.DisabledState.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(169)))), ((int)(((byte)(169)))), ((int)(((byte)(169)))));
            this.completeSaleButton.DisabledState.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(141)))), ((int)(((byte)(141)))), ((int)(((byte)(141)))));
            this.completeSaleButton.FillColor = System.Drawing.Color.FromArgb(((int)(((byte)(139)))), ((int)(((byte)(95)))), ((int)(((byte)(191)))));
            this.completeSaleButton.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.completeSaleButton.ForeColor = System.Drawing.Color.White;
            this.completeSaleButton.Location = new System.Drawing.Point(736, 470);
            this.completeSaleButton.Name = "completeSaleButton";
            this.completeSaleButton.Size = new System.Drawing.Size(200, 40);
            this.completeSaleButton.TabIndex = 10;
            this.completeSaleButton.Text = "Complete sale";
            // 
            // NewSalePage
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(250)))), ((int)(((byte)(247)))), ((int)(((byte)(253)))));
            this.Controls.Add(this.completeSaleButton);
            this.Controls.Add(this.trackingBox);
            this.Controls.Add(this.walkInBox);
            this.Controls.Add(this.saleGrid);
            this.Controls.Add(this.addButton);
            this.Controls.Add(this.quantityBox);
            this.Controls.Add(this.medicineBox);
            this.Controls.Add(this.searchBox);
            this.Controls.Add(this.newSaleTitleLabel);
            this.Name = "NewSalePage";
            this.Size = new System.Drawing.Size(960, 680);
            this.Load += new System.EventHandler(this.NewSalePage_Load);
            ((System.ComponentModel.ISupportInitialize)(this.quantityBox)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.saleGrid)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private Guna.UI2.WinForms.Guna2HtmlLabel newSaleTitleLabel;
        private Guna.UI2.WinForms.Guna2TextBox searchBox;
        private Guna.UI2.WinForms.Guna2ComboBox medicineBox;
        private Guna.UI2.WinForms.Guna2NumericUpDown quantityBox;
        private Guna.UI2.WinForms.Guna2Button addButton;
        private Guna.UI2.WinForms.Guna2DataGridView saleGrid;
        private Guna.UI2.WinForms.Guna2TextBox walkInBox;
        private Guna.UI2.WinForms.Guna2TextBox trackingBox;
        private Guna.UI2.WinForms.Guna2Button completeSaleButton;
    }
}
